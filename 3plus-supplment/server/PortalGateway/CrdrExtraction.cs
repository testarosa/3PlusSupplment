using System.Net;
using System.Text.Json;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Http.Features;

static class CrdrExtraction
{
    private const int MaxBytes = 10 * 1024 * 1024;
    private static readonly SemaphoreSlim ActiveRequests = new(5);
    private static readonly SemaphoreSlim OceanRequests = new(10, 10);
    private static readonly Dictionary<string, byte[]> Signatures = new(StringComparer.OrdinalIgnoreCase)
    {
        ["application/pdf"] = "%PDF-"u8.ToArray(),
        ["image/png"] = Convert.FromHexString("89504E470D0A1A0A"),
        ["image/jpeg"] = Convert.FromHexString("FFD8FF")
    };

    public static void Map(WebApplication app)
    {
        MapDocument(app, "/crdr-ai/split", "CrdrSplitContract", "invoice_pages", ReadPageGroups);
        MapDocument(app, "/crdr-ai/extract", "CrdrExtractionContract", "credit_debit_note", ReadCrdr);
        MapDocument(app, "/ap-invoice-ai/extract", "ApInvoiceExtractionContract", "ap_invoice", ReadApInvoice);
        MapDocument(app, "/ocean-inbound-ai/extract", "OceanMblExtractionContract", "ocean_master_bill", OceanMblExtraction.Read);
    }

    private static void MapDocument(WebApplication app, string route, string resource, string schemaName,
        Func<string, object?> readDraft)
    {
        using var contractStream = typeof(CrdrExtraction).Assembly.GetManifestResourceStream(resource)
            ?? throw new InvalidOperationException($"The {resource} extraction contract is missing.");
        using var contract = JsonDocument.Parse(contractStream);
        var instructions = contract.RootElement.GetProperty("instructions").GetString();
        var schema = contract.RootElement.GetProperty("schema").Clone();
        var ocean = schemaName == "ocean_master_bill";
        var houseSchema = ocean ? OceanMblExtraction.HouseSchema(schema) : schema;
        var slots = ocean ? OceanRequests : ActiveRequests;
        var oceanEffort = schemaName == "ocean_master_bill" ? OceanMblExtraction.ReasoningEffort(app.Configuration["AzureExtraction:OceanReasoningEffort"]) : null;
        var key = app.Configuration["AzureExtraction:ApiKey"]?.Trim();
        var deployment = app.Configuration["AzureExtraction:Deployment"]?.Trim();
        var endpoint = app.Configuration["AzureExtraction:Endpoint"]?.Trim() ?? "";
        var configured = !string.IsNullOrEmpty(key) && !string.IsNullOrEmpty(deployment) &&
            Regex.IsMatch(endpoint, @"\Ahttps://[a-z0-9-]+\.(?:openai\.azure\.com|services\.ai\.azure\.com)/?\z", RegexOptions.IgnoreCase);

        app.MapPost(route, async (HttpContext context, IHttpClientFactory clients) =>
        {
            if (!configured) return Error(503, "3Plus AI extraction is not configured on this server.");
            var request = context.Request;
            var documentType = request.Query["documentType"].ToString();
            if (schemaName == "ocean_master_bill" && documentType is not ("" or "master" or "house")) return Error(400, "Choose master or house document type.");
            var mime = request.ContentType?.ToLowerInvariant() ?? "";
            var legacyWorkbook = schemaName == "ocean_master_bill" && mime == "application/vnd.ms-excel";
            var workbook = legacyWorkbook || schemaName == "ocean_master_bill" && mime == "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
            var signature = workbook ? "PK"u8.ToArray() : Signatures.GetValueOrDefault(mime);
            if (signature is null) return Error(415, "Choose a supported PDF, PNG, JPEG" + (schemaName == "ocean_master_bill" ? ", XLS, or XLSX file." : " file."));
            if (request.ContentLength > MaxBytes) return Error(413, "The file must be 10 MB or smaller.");
            var houseOnly = ocean && documentType == "house";
            var extractionInstructions = ocean && (houseOnly || !workbook)
                ? OceanMblExtraction.Instructions(instructions ?? "", documentType) : instructions;
            if (!await slots.WaitAsync(ocean ? 15000 : 0, context.RequestAborted))
                return Error(429, "Extraction is busy. Try again shortly.");

            try
            {
                if (context.Features.Get<IHttpMaxRequestBodySizeFeature>() is { IsReadOnly: false } limit)
                    limit.MaxRequestBodySize = MaxBytes;

                var documentTime = System.Diagnostics.Stopwatch.StartNew();
                using var file = new MemoryStream((int)(request.ContentLength ?? 0));
                var buffer = new byte[64 * 1024];
                int read;
                while ((read = await request.Body.ReadAsync(buffer, context.RequestAborted)) > 0)
                {
                    if (file.Length + read > MaxBytes) return Error(413, "The file must be 10 MB or smaller.");
                    file.Write(buffer, 0, read);
                }
                if (workbook)
                {
                    if (!OceanMblExtraction.TryWorkbookFormat(file.GetBuffer().AsSpan(0, (int)file.Length), out legacyWorkbook))
                        return Error(415, "The file is not a supported Excel workbook.");
                }
                else if (!file.GetBuffer().AsSpan(0, (int)file.Length).StartsWith(signature))
                    return Error(415, "The file content does not match its type.");

                var pdf = ocean && mime == "application/pdf" && documentType is "master" or "house"
                    ? BillPdf.Prepare(file, houseOnly) : null;
                var dataUrl = workbook ? null : $"data:{mime};base64,{Convert.ToBase64String(file.GetBuffer(), 0, (int)file.Length)}";
                var layout = workbook ? new IsfLayout() : null;
                var workbookText = workbook ? OceanMblExtraction.Workbook(file, legacyWorkbook, layout) : null;
                object document = workbook ? new { type = "input_text", text = workbookText } : mime == "application/pdf"
                    ? new { type = "input_file", filename = schemaName + ".pdf", file_data = dataUrl }
                    : new { type = "input_image", image_url = dataUrl, detail = "high" };
                documentTime.Stop();
                var isfTiming = "";
                var scope = context.User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
                if (layout is { Eligible: true } && !string.IsNullOrEmpty(scope))
                {
                    var scopeKey = documentType + "/" + scope;
                    var fast = layout.TryDraft(scopeKey, houseOnly);
                    var mode = "layout";
                    var timing = System.Diagnostics.Stopwatch.StartNew();
                    var outcome = "invalid-layout";
                    if (fast == null)
                    {
                        mode = "hybrid";
                        using var probe = new HttpRequestMessage(HttpMethod.Post, endpoint.TrimEnd('/') + "/openai/v1/responses");
                        probe.Headers.Add("api-key", key!);
                        probe.Content = JsonContent.Create(new
                        {
                            model = deployment, store = false, instructions = IsfLayout.Instructions,
                            input = layout.Prompt,
                            text = new { format = new { type = "json_schema", name = "isf_layout", strict = true, schema = IsfLayout.Schema } },
                            max_output_tokens = 1800,
                            reasoning = oceanEffort is null ? null : new { effort = oceanEffort }
                        }, options: new JsonSerializerOptions(JsonSerializerDefaults.Web) { DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull });
                        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(context.RequestAborted);
                        timeout.CancelAfter(TimeSpan.FromSeconds(10));
                        try
                        {
                            using var reply = await clients.CreateClient("azure-extraction").SendAsync(probe, timeout.Token);
                            if (reply.StatusCode == HttpStatusCode.TooManyRequests) return Error(429, "3Plus AI is busy. Try again shortly.");
                            if (!reply.IsSuccessStatusCode) outcome = "http-" + (int)reply.StatusCode;
                            else
                            {
                                var plan = OutputText(await reply.Content.ReadFromJsonAsync<AzureResult>(cancellationToken: timeout.Token));
                                if (plan != null) fast = layout.TryDraft(scopeKey, houseOnly, plan);
                                else outcome = "incomplete";
                            }
                        }
                        catch (Exception ex) when (!context.RequestAborted.IsCancellationRequested &&
                            ex is OperationCanceledException or JsonException or HttpRequestException) { outcome = timeout.IsCancellationRequested ? "timeout" : "request-error"; }
                    }
                    if (fast != null)
                    {
                        context.Response.Headers["X-Isf-Mode"] = mode;
                        context.Response.Headers["Server-Timing"] = FormattableString.Invariant($"document;dur={documentTime.Elapsed.TotalMilliseconds:F1}, {mode};dur={timing.Elapsed.TotalMilliseconds:F1}");
                        return Results.Ok(fast);
                    }
                    isfTiming = FormattableString.Invariant($"isf-{outcome};dur={timing.Elapsed.TotalMilliseconds:F1}, ");
                    app.Logger.LogInformation("ISF layout fallback {Outcome} after {ElapsedMs} ms", outcome, timing.ElapsedMilliseconds);
                }
                if (workbook) context.Response.Headers["X-Isf-Mode"] = "full";
                var aiTime = System.Diagnostics.Stopwatch.StartNew();
                var validationTime = new System.Diagnostics.Stopwatch();
                object? draft;
                while (true)
                {
                    var contractSchema = houseOnly ? houseSchema : schema;
                    object content = pdf == null ? document : new { type = "input_text", text = pdf.Text };
                    using var azureRequest = new HttpRequestMessage(HttpMethod.Post, endpoint.TrimEnd('/') + "/openai/v1/responses");
                    azureRequest.Headers.Add("api-key", key!);
                    azureRequest.Content = JsonContent.Create(new
                    {
                        model = deployment, store = false, instructions = pdf == null ? extractionInstructions : pdf.Instructions(),
                        input = new[] { new { role = "user", content = new[] { content } } },
                        text = new { format = new { type = "json_schema", name = houseOnly ? "ocean_house_bill" : schemaName, strict = true, schema = pdf?.Reduce(contractSchema) ?? contractSchema } },
                        max_output_tokens = schemaName == "ocean_master_bill" ? 24000 : 5000,
                        reasoning = oceanEffort is null ? null : new { effort = oceanEffort }
                    }, options: new JsonSerializerOptions(JsonSerializerDefaults.Web) { DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull });

                    using var response = await clients.CreateClient("azure-extraction").SendAsync(azureRequest, context.RequestAborted);
                    if (response.StatusCode == HttpStatusCode.TooManyRequests) return Error(429, "3Plus AI is busy. Try again shortly.");
                    if (response.StatusCode == HttpStatusCode.BadRequest && pdf != null)
                    {
                        app.Logger.LogWarning("Ocean PDF {Role} fallback: AI request rejected",documentType);
                        pdf = null;
                        continue;
                    }
                    if (!response.IsSuccessStatusCode) return Error(502, "3Plus AI could not process the document. Try again or enter charges manually.");
                    var result = await response.Content.ReadFromJsonAsync<AzureResult>(cancellationToken: context.RequestAborted);
                    var output = OutputText(result);
                    if (string.IsNullOrWhiteSpace(output) && pdf == null) return Error(422, "3Plus AI did not return a complete extraction.");

                    aiTime.Stop();
                    validationTime.Start();
                    draft = pdf != null ? pdf.Restore(output ?? "") : houseOnly ? OceanMblExtraction.ReadHouse(output!) : readDraft(output!);
                    validationTime.Stop();
                    if (pdf == null || draft != null) break;
                    app.Logger.LogInformation("Ocean PDF {Role} fallback after {ElapsedMs} ms: {Status}",documentType,aiTime.ElapsedMilliseconds,result?.Status);
                    pdf = null;
                    aiTime.Start();
                }
                if (ocean && mime == "application/pdf")
                    context.Response.Headers["X-Bill-Pdf"] = pdf == null ? "full" : "hybrid";
                if (schemaName == "ocean_master_bill")
                    context.Response.Headers["Server-Timing"] = FormattableString.Invariant($"document;dur={documentTime.Elapsed.TotalMilliseconds:F1}, {isfTiming}ai;dur={aiTime.Elapsed.TotalMilliseconds:F1}, validate;dur={validationTime.Elapsed.TotalMilliseconds:F1}");
                if (draft is Draft note && note.PrintedNetAmount is decimal printed && note.Lines is not null &&
                    decimal.Round(note.Lines.Sum(line => line!.Debit!.Value - line.Credit!.Value), 2) != decimal.Round(printed, 2))
                {
                    var original = note.Lines.Select(line => new CrdrReconciliation.Line(line!.Description!, line.Debit!.Value, line.Credit!.Value)).ToArray();
                    var proposal = await CrdrReconciliation.Propose(clients.CreateClient("azure-extraction"), endpoint, key!, deployment!, document, note, original, printed, context.RequestAborted);
                    draft = note with { Reconciliation = proposal };
                }
                return draft is null
                    ? Error(422, schemaName == "ocean_master_bill" ? "A complete master/house extraction could not be verified. Check the document, or split files containing more than 30 house bills." : schemaName == "credit_debit_note"
                        ? "No reliable charges were found for one note. If the PDF contains several notes, split it and upload the separate files to CR/DR Batch."
                        : "No reliable charge lines were found. Check the document or enter charges manually.")
                    : Results.Ok(draft);
            }
            catch (BadHttpRequestException error) when (error.StatusCode == 413)
            {
                return Error(413, "The file must be 10 MB or smaller.");
            }
            catch (OperationCanceledException) when (!context.RequestAborted.IsCancellationRequested)
            {
                return Error(504, "3Plus AI timed out. Try again or enter charges manually.");
            }
            catch (Exception error) when (error is HttpRequestException or JsonException)
            {
                return Error(502, "Extraction failed. Try again or enter charges manually.");
            }
            catch (Exception error) when (error is InvalidDataException or System.Xml.XmlException or FormatException or OverflowException)
            {
                return Error(422, "The workbook could not be read safely. Use an unencrypted XLS or XLSX workbook with fewer than 500 KB of cell text.");
            }
            finally { slots.Release(); }
        }).RequireAuthorization().RequireRateLimiting(schemaName == "ocean_master_bill" ? "mbl-extraction" : "extraction");
    }

    private static Draft? ReadCrdr(string output)
    {
        var draft = JsonSerializer.Deserialize<Draft>(output, JsonSerializerOptions.Web);
        if (draft is null) return null;
        try
        {
            draft = draft with { Lines = draft.Lines?.Select(NormalizeCharge).ToArray(),
                ProfitShare = NormalizeCharge(draft.ProfitShare) };
        }
        catch (OverflowException) { return null; }
        return draft.NoteType is ("credit" or "debit" or "mixed") &&
            (draft.ProfitShare is null || (draft.ProfitShare.Debit is >= 0 && draft.ProfitShare.Credit is >= 0)) && draft.Lines is { Length: > 0 } &&
            draft.Lines.All(line => line is not null && !string.IsNullOrWhiteSpace(line.Description) &&
                line.Debit is >= 0 && line.Credit is >= 0 && (line.Debit != 0 || line.Credit != 0))
            ? draft : null;
    }

    private static Charge? NormalizeCharge(Charge? line)
    {
        if (line?.Debit is not decimal debit || line.Credit is not decimal credit) return line;
        return line with { Debit = Math.Max(debit, 0) + (credit < 0 ? -credit : 0),
            Credit = Math.Max(credit, 0) + (debit < 0 ? -debit : 0) };
    }

    private static ApDraft? ReadApInvoice(string output)
    {
        var draft = JsonSerializer.Deserialize<ApDraft>(output, JsonSerializerOptions.Web);
        return draft is not null && ((draft.IsInvoice && draft.DocumentType is (null or "invoice")) || (draft.DocumentType == "delivery_order" && !draft.IsInvoice)) && draft.InvoicePages is { Length: > 0 } &&
            draft.InvoicePages.All(page => page > 0) &&
            (draft.PrintedAmount is null ? draft.PrintedAmountKind is null : draft.PrintedAmountKind is "invoice_total" or "balance") &&
            draft.Lines is not null && (draft.DocumentType == "delivery_order" || draft.Lines.Length > 0) &&
            draft.Lines.All(line => line?.Amount is not null && !string.IsNullOrWhiteSpace(line.Description))
            ? draft : null;
    }

    private static PageGroups? ReadPageGroups(string output)
    {
        var draft = JsonSerializer.Deserialize<PageGroups>(output, JsonSerializerOptions.Web);
        return draft?.Confident == true && draft.Documents is { Length: > 0 } &&
            draft.Documents.All(document => document?.Pages is { Length: > 0 } && document.Pages.All(page => page > 0))
            ? draft : null;
    }
    private sealed record PageGroups(bool Confident, PageGroup?[]? Documents);
    private sealed record PageGroup(int[]? Pages);

    private static IResult Error(int statusCode, string message) => Results.Json(new { message }, statusCode: statusCode);

    private static string? OutputText(AzureResult? result) => result?.Status == "completed" ? result.Output?
        .Where(item => item.Type == "message").SelectMany(item => item.Content ?? [])
        .FirstOrDefault(part => part.Type == "output_text")?.Text : null;

    private sealed record AzureResult(string? Status, AzureItem[]? Output);
    private sealed record AzureItem(string? Type, AzurePart[]? Content);
    private sealed record AzurePart(string? Type, string? Text);
    private sealed record Draft(string? NoteType, string? NoteNumber, string? ReferenceNumber, string? HblNumber, string? MblNumber,
        string? AgentName, string? Currency, string? InvoiceDate, string? DueDate, decimal? PrintedNetAmount, Charge? ProfitShare, Charge?[]? Lines, CrdrReconciliation.Proposal? Reconciliation = null);
    private sealed record Charge(string? Description, decimal? Debit, decimal? Credit);
    private sealed record ApDraft(bool IsInvoice, int[]? InvoicePages, string? InvoiceNumber, string? VendorName,
        string? ReferenceNumber, string? MblNumber, string? HblNumber, string? Currency, string? InvoiceDate,
        string? DueDate, decimal? PrintedAmount, string? PrintedAmountKind, ApCharge?[]? Lines, string? DocumentType, string? DeliveryOrderNumber);
    private sealed record ApCharge(string? BillingCode, string? Description, decimal? Amount);
}
