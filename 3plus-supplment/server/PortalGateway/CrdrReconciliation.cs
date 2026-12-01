using System.Text.Json;

static class CrdrReconciliation
{
    internal sealed record Line(string Description, decimal Debit, decimal Credit);
    internal sealed record Change(int? LineNumber, string Action, string Description, decimal Debit, decimal Credit, string Reason, int Page, string SourceText);
    internal sealed record Proposal(string Status, string Explanation, Change[] Changes, Line[]? Lines = null, Line[]? OriginalLines = null);
    internal static Proposal Unresolved(Line[] original) => new("unresolved", "AI could not support a correction from the document. Review the original note and correct the charges manually.", [], null, original);

    internal static Proposal Validate(string output, Line[] original, decimal printed)
    {
        var proposal = JsonSerializer.Deserialize<Proposal>(output, JsonSerializerOptions.Web);
        if(proposal?.Status == "unresolved" && !string.IsNullOrWhiteSpace(proposal.Explanation) && proposal.Explanation.Length <= 4000)
            return Unresolved(original) with { Explanation = proposal.Explanation };
        if (proposal is null || string.IsNullOrWhiteSpace(proposal.Explanation) || proposal.Explanation.Length > 4000 ||
            proposal.Status != "proposed" || proposal.Changes is not { Length: > 0 and <= 50 }) return Unresolved(original);
        var replaced = new Dictionary<int, Change>();
        var added = new List<Line>();
        foreach (var change in proposal.Changes)
        {
            if (change is null || change.Page <= 0 || string.IsNullOrWhiteSpace(change.Reason) || change.Reason.Length > 2000 ||
                string.IsNullOrWhiteSpace(change.SourceText) || change.SourceText.Length > 2000 || string.IsNullOrWhiteSpace(change.Description) || change.Description.Length > 100 ||
                change.Debit < 0 || change.Credit < 0 || change.Debit > 1000000000000m || change.Credit > 1000000000000m ||
                decimal.Round(change.Debit, 2) != change.Debit || decimal.Round(change.Credit, 2) != change.Credit) return Unresolved(original);
            if (change.Action == "add" && change.LineNumber is null && (change.Debit != 0 || change.Credit != 0))
                added.Add(new(change.Description, change.Debit, change.Credit));
            else if (change.Action is ("remove" or "replace") && change.LineNumber is int index && index > 0 && index <= original.Length && !replaced.ContainsKey(index) &&
                (change.Action == "remove" || change.Debit != 0 || change.Credit != 0)) replaced[index] = change;
            else return Unresolved(original);
        }
        var lines = original.Select((line, index) => !replaced.TryGetValue(index + 1, out var change) ? line :
            change.Action == "remove" ? null : new Line(change.Description, change.Debit, change.Credit)).Where(line => line is not null).Cast<Line>().Concat(added).ToArray();
        if (lines.Length is < 1 or > 500 || decimal.Round(lines.Sum(line => line.Debit - line.Credit), 2) != decimal.Round(printed, 2)) return Unresolved(original);
        return proposal with { Lines = lines, OriginalLines = original };
    }

    internal static async Task<Proposal> Propose(HttpClient client, string endpoint, string key, string deployment, object document, object draft, Line[] original, decimal printed, CancellationToken cancellation)
    {
        try
        {
            using var stream = typeof(CrdrReconciliation).Assembly.GetManifestResourceStream("CrdrReconciliationContract")!;
            using var contract = JsonDocument.Parse(stream);
            using var request = new HttpRequestMessage(HttpMethod.Post, endpoint.TrimEnd('/') + "/openai/v1/responses");
            request.Headers.Add("api-key", key);
            request.Content = JsonContent.Create(new { model = deployment, store = false, instructions = contract.RootElement.GetProperty("instructions").GetString(),
                input = new[] { new { role = "user", content = new object[] { document, new { type = "input_text", text = "Original extracted draft: " + JsonSerializer.Serialize(draft, JsonSerializerOptions.Web) } } } },
                text = new { format = new { type = "json_schema", name = "crdr_reconciliation", strict = true, schema = contract.RootElement.GetProperty("schema") } }, max_output_tokens = 6500 });
            using var response = await client.SendAsync(request, cancellation);
            if (!response.IsSuccessStatusCode) return Unresolved(original);
            using var result = JsonDocument.Parse(await response.Content.ReadAsStringAsync(cancellation));
            if (result.RootElement.GetProperty("status").GetString() != "completed") return Unresolved(original);
            var output = result.RootElement.GetProperty("output").EnumerateArray().Where(item => item.GetProperty("type").GetString() == "message")
                .SelectMany(item => item.GetProperty("content").EnumerateArray()).First(item => item.GetProperty("type").GetString() == "output_text").GetProperty("text").GetString();
            return Validate(output!, original, printed);
        }
        catch (Exception error) when (error is JsonException or InvalidOperationException or KeyNotFoundException or HttpRequestException or OperationCanceledException or OverflowException)
        { cancellation.ThrowIfCancellationRequested(); return Unresolved(original); }
    }
}
