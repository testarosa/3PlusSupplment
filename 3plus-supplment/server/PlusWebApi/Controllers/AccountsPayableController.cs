using PlusWebApi.Services;
using System.Data;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PlusWebApi.Contracts.AccountsPayable;
using PlusWebApi.Contracts.Common;
using PlusWebApi.Data;
using PlusWebApi.Models;

namespace PlusWebApi.Controllers;

[ApiController]
[Route("api/accounts-payable")]
public sealed class AccountsPayableController(PlusDbContext dbContext, IConfiguration configuration) : ControllerBase
{
    private const int MaximumPageSize = 100;
    private const string HeaderTable = "T_APHD";
    private const string DetailTable = "T_APDETAIL";
    private const int MaximumEditLines = 500;
    private const int EdiInvoiceNumberLength = 20;
    private const int EdiBillingCodeLength = 10;
    private static readonly DateTime SmallDateTimeMinimum = new(1900, 1, 1);
    private static readonly DateTime SmallDateTimeMaximum = new(2079, 6, 6, 23, 59, 59);

    [HttpGet("billing-codes")]
    public async Task<IActionResult> SearchBillingCodes([FromQuery] string? search, CancellationToken token)
    {
        var term = search?.Trim().ToUpperInvariant();
        if (string.IsNullOrEmpty(term)) return Ok(Array.Empty<object>());
        if (term.Length > 100) return BadRequest(new ProblemDetails { Title = "Enter a shorter billing code search." });

        var prefix = $"{EscapeLikePattern(term)}%";
        var pattern = $"%{EscapeLikePattern(term)}%";
        var codes = await dbContext.TCodecharges.AsNoTracking()
            .Where(charge => charge.FAp == "1" && charge.FCode != "" &&
                (EF.Functions.Like(charge.FCode.ToUpper(), pattern) ||
                 EF.Functions.Like(charge.FDescription.ToUpper(), pattern)))
            .OrderByDescending(charge => charge.FCode.ToUpper() == term)
            .ThenByDescending(charge => EF.Functions.Like(charge.FCode.ToUpper(), prefix))
            .ThenBy(charge => charge.FCode)
            .Select(charge => new { code = charge.FCode.Trim(), description = charge.FDescription.Trim() })
            .Take(12).ToListAsync(token);
        return Ok(codes);
    }

    [HttpGet("vendors")]
    public async Task<IActionResult> SearchVendors([FromQuery] string? search, CancellationToken token)
    {
        var term = search?.Trim().ToUpperInvariant();
        if (string.IsNullOrEmpty(term)) return Ok(Array.Empty<object>());
        if (term.Length > 120) return BadRequest(new ProblemDetails { Title = "Enter a shorter vendor search." });

        int.TryParse(term, out var id);
        if (term.Length < 2 && id <= 0) return Ok(Array.Empty<object>());
        var pattern = $"%{EscapeLikePattern(term)}%";
        var prefix = $"{EscapeLikePattern(term)}%";
        var matches = await SelectableVendors()
            .Where(company => company.FSname != "" &&
                (company.FId == id || EF.Functions.Like(company.FSname.ToUpper(), pattern) ||
                    EF.Functions.Like(company.FFname.ToUpper(), pattern)))
            .OrderByDescending(company => company.FId == id)
            .ThenByDescending(company => EF.Functions.Like(company.FSname.ToUpper(), prefix))
            .ThenBy(company => company.FSname).ThenBy(company => company.FId)
            .Select(company => new { id = company.FId, name = company.FSname.Trim() })
            .Take(12).ToListAsync(token);
        return Ok(matches);
    }

    private IQueryable<TCompany> SelectableVendors() =>
        dbContext.TCompanies.AsNoTracking().Where(company => company.FId > 0 &&
            company.FInActive != "1" && company.FInActive.ToUpper() != "Y");

    [HttpGet("invoices")]
    [ProducesResponseType<PagedResponse<AccountsPayableInvoiceDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResponse<AccountsPayableInvoiceDto>>> GetInvoices(
        [FromQuery] string? search,
        [FromQuery] string? invoiceNumber,
        [FromQuery] string? vendor,
        [FromQuery] string? userName,
        [FromQuery] DateOnly? startDate,
        [FromQuery] DateOnly? endDate,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 25,
        CancellationToken cancellationToken = default)
    {
        (page, pageSize) = NormalizePaging(page, pageSize);
        if ((startDate.HasValue && endDate.HasValue && startDate > endDate) ||
            (startDate is { Year: < 1900 or > 2079 }) || (endDate is { Year: < 1900 or > 2079 }))
            return BadRequest(new ProblemDetails { Title = "Enter a valid post date range." });

        var query = CreateInvoicePageQuery(search, invoiceNumber, vendor, userName,
            startDate?.ToDateTime(TimeOnly.MinValue), endDate?.ToDateTime(TimeOnly.MinValue).AddDays(1));
        var totalCount = await query.CountAsync(cancellationToken);
        var firstRow = ((long)page - 1) * pageSize;
        if (firstRow >= totalCount) return Ok(ToPagedResponse<AccountsPayableInvoiceDto>([], page, pageSize, totalCount));

        // TOP and an ID exclusion subquery also work with SQL Server compatibility level 100.
        var priorIds = query.OrderByDescending(invoice => invoice.FPostDate).ThenByDescending(invoice => invoice.FId)
            .Take((int)firstRow).Select(invoice => invoice.FId);
        var selected = query.Where(invoice => !priorIds.Contains(invoice.FId))
            .OrderByDescending(invoice => invoice.FPostDate).ThenByDescending(invoice => invoice.FId).Take(pageSize);
        var items = await ProjectInvoices(selected)
            .ToListAsync(cancellationToken);
        return Ok(ToPagedResponse(items, page, pageSize, totalCount));
    }

    [HttpGet("invoices/{id:int}")]
    [ProducesResponseType<AccountsPayableInvoiceDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<AccountsPayableInvoiceDto>> GetInvoice(int id, CancellationToken cancellationToken)
    {
        var invoice = await GetInvoiceDto(id, cancellationToken);
        return invoice is null ? NotFound() : Ok(invoice);
    }

    [HttpGet("invoices/{id:int}/edit")]
    public async Task<ActionResult<AccountsPayableEditSnapshot>> GetEditSnapshot(int id, CancellationToken token)
    {
        await using var transaction = await dbContext.Database.BeginTransactionAsync(IsolationLevel.Serializable, token);
        var invoice = await dbContext.TAphds.AsNoTracking().SingleOrDefaultAsync(item => item.FId == id, token);
        if (invoice is null) return NotFound();
        var lines = await ReadEditLines(id, token);
        var reason = await GetEditLock(invoice, lines, token);
        var header = await GetInvoiceDto(id, token);
        // Editing locks must not prevent read-only review of invoice charge lines.
        var details = await ProjectLines(dbContext.TApdetails.AsNoTracking().Where(item => item.FAphdid == id)
            .OrderBy(item => item.FId)).ToArrayAsync(token);
        await transaction.CommitAsync(token);
        return Ok(new AccountsPayableEditSnapshot(header!, details, GetEditRevision(invoice, lines), reason));
    }

    [HttpPut("invoices/{id:int}/edit")]
    public async Task<IActionResult> SaveEdit(int id, AccountsPayableEditRequest request, CancellationToken token)
    {
        var secret = configuration["AccountsPayable:PortalWriteKey"];
        if (string.IsNullOrWhiteSpace(secret))
            return Problem(title: "AP invoice editing is not configured.", statusCode: 503);
        var supplied = Request.Headers["X-AP-Write-Key"].ToString();
        if (!CryptographicOperations.FixedTimeEquals(Encoding.UTF8.GetBytes(secret), Encoding.UTF8.GetBytes(supplied)))
            return StatusCode(StatusCodes.Status403Forbidden);
        var actor = Request.Headers["X-AP-Operator"].ToString();
        if (string.IsNullOrWhiteSpace(actor) || actor.Length > 10 || actor.Any(char.IsControl))
            return Problem(title: "Your employee ID cannot be recorded in PLUS.", statusCode: 400);

        ValidateSmallDateTime(nameof(request.InvoiceDate), AtMidnight(request.InvoiceDate));
        ValidateSmallDateTime(nameof(request.PostDate), AtMidnight(request.PostDate));
        request.DueDate ??= DefaultDueDate(request.InvoiceDate);
        if (request.InvoiceDate is null) ModelState.AddModelError(nameof(request.InvoiceDate), "Invoice date is required.");
        if (request.DueDate is null) ModelState.AddModelError(nameof(request.DueDate), "Due date is required.");
        ValidateSmallDateTime(nameof(request.DueDate), AtMidnight(request.DueDate));
        if (request.DueDate < request.InvoiceDate)
            ModelState.AddModelError(nameof(request.DueDate), "Due date must be on or after the invoice date.");
        if (string.IsNullOrWhiteSpace(request.InvoiceNumber))
            ModelState.AddModelError(nameof(request.InvoiceNumber), "Enter an invoice number.");
        if (request.Lines.Any(line => line is null))
            ModelState.AddModelError(nameof(request.Lines), "Each charge needs a valid line.");
        if (!ModelState.IsValid) return ValidationProblem(ModelState);
        foreach (var line in request.Lines)
            ValidateSmallDateTime("Charge post date", AtMidnight(line.PostDate));
        if (!ModelState.IsValid) return ValidationProblem(ModelState);

        await using var transaction = await dbContext.Database.BeginTransactionAsync(IsolationLevel.Serializable, token);
        // Take an update lock on the header before checking the related accounting records.
        var invoice = await dbContext.TAphds.FromSqlInterpolated(
            $"SELECT * FROM T_APHD WITH (UPDLOCK, HOLDLOCK) WHERE F_ID = {id}").SingleOrDefaultAsync(token);
        if (invoice is null) return NotFound();
        var lines = await ReadEditLines(id, token);
        var reason = await GetEditLock(invoice, lines, token);
        if (reason is not null) return Problem(title: reason, statusCode: 409);
        if (!StringComparer.Ordinal.Equals(GetEditRevision(invoice, lines), request.Revision))
            return Problem(title: "This invoice changed. Reload it before saving.", statusCode: 409);
        if (!lines.Select(line => line.FId).SequenceEqual(request.Lines.Select(line => line.Id).Order()))
            return Problem(title: "The submitted charge lines do not match this invoice.", statusCode: 400);

        if (request.PayToCompanyId is int vendorId && vendorId != invoice.FPayTo)
        {
            if (!await SelectableVendors().AnyAsync(company => company.FId == vendorId && company.FSname != "", token))
                return Problem(title: "Select an active PLUS vendor.", statusCode: 400);
            invoice.FPayTo = vendorId;
        }

        var edits = request.Lines.ToDictionary(line => line.Id);
        decimal adjustment = 0;
        foreach (var line in lines)
        {
            var edit = edits[line.FId];
            var nextAmount = edit.Amount!.Value;
            var amountChanged = (double)nextAmount != line.FAmount && nextAmount != (decimal)line.FAmount;
            if (amountChanged && (nextAmount < -1_000_000_000_000m ||
                nextAmount > 1_000_000_000_000m || line.FExpAmount != 0))
                return Problem(title: "Charge amount is out of range or has a linked expense amount.", statusCode: 400);
            if (amountChanged)
            {
                adjustment += nextAmount - (decimal)line.FAmount;
                line.FAmount = (double)nextAmount;
            }
            if (line.FBillingCode != edit.BillingCode) line.FBillingCode = Clean(edit.BillingCode);
            if (line.FDescription != edit.Description) line.FDescription = Clean(edit.Description);
            line.FPostDate = ApplyDate(line.FPostDate, edit.PostDate);
        }

        if (adjustment != 0)
        {
            var nextTotal = (decimal)invoice.FInvoiceAmt + adjustment;
            if (nextTotal < 0 || nextTotal > 1_000_000_000_000m)
                return Problem(title: "The updated invoice amount is out of range.", statusCode: 400);
            invoice.FInvoiceAmt = (double)nextTotal;
        }
        if (invoice.FInvoiceNo != request.InvoiceNumber) invoice.FInvoiceNo = Clean(request.InvoiceNumber);
        if (invoice.FDescript != request.Description) invoice.FDescript = Clean(request.Description);
        invoice.FInvoiceDate = ApplyDate(invoice.FInvoiceDate, request.InvoiceDate);
        invoice.FPostDate = ApplyDate(invoice.FPostDate, request.PostDate);
        invoice.FDueDate = ApplyDate(invoice.FDueDate, request.DueDate);
        invoice.FTerms = CalculateTerms(request.InvoiceDate, request.DueDate) ?? invoice.FTerms;
        if ((invoice.FInvoiced == "1" || invoice.FInvoiced == "Y") != request.IsInvoiced)
            invoice.FInvoiced = request.IsInvoiced ? "1" : "0";
        invoice.FU2id = actor;
        invoice.FU2date = DateTime.Now;
        await dbContext.SaveChangesAsync(token);
        await transaction.CommitAsync(token);
        return NoContent();
    }

    private Task<TApdetail[]> ReadEditLines(int id, CancellationToken token) =>
        dbContext.TApdetails.Where(line => line.FAphdid == id).OrderBy(line => line.FId)
            .Take(MaximumEditLines + 1).ToArrayAsync(token);

    private async Task<string?> GetEditLock(TAphd invoice, TApdetail[] lines, CancellationToken token)
    {
        if (invoice.FBlock == "1" || invoice.FBlock == "Y") return "This invoice is blocked in PLUS.";
        if (lines.Length > MaximumEditLines) return "This invoice exceeds the portal's editable charge limit.";
        var id = invoice.FId;
        if (invoice.FPaidAmt != 0 || invoice.FPaidDate > SmallDateTimeMinimum || !string.IsNullOrWhiteSpace(invoice.FCheckNo) ||
            await dbContext.TDepodetails.AnyAsync(item => item.FTbname == HeaderTable && item.FTbid == id, token))
            return "This invoice already has payment activity.";
        if (await dbContext.TSliphds.AnyAsync(item => item.FTbname == HeaderTable && item.FTbid == id, token) ||
            await dbContext.TSlipdetails.AnyAsync(item => item.FStbname == DetailTable &&
                dbContext.TApdetails.Any(line => line.FAphdid == id && line.FId == item.FStbid), token))
            return "This invoice or its charges already have journal entries.";
        return null;
    }

    private static string GetEditRevision(TAphd invoice, TApdetail[] lines) =>
        Convert.ToHexString(SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(new { invoice, lines })));

    private static DateTime? AtMidnight(DateOnly? value) => value?.ToDateTime(TimeOnly.MinValue);

    private static DateOnly? DefaultDueDate(DateOnly? invoiceDate) =>
        invoiceDate.HasValue && invoiceDate.Value <= DateOnly.MaxValue.AddDays(-30) ? invoiceDate.Value.AddDays(30) : null;

    private static int? CalculateTerms(DateOnly? invoiceDate, DateOnly? dueDate) =>
        dueDate is null ? 0 : dueDate.Value.DayNumber - invoiceDate?.DayNumber;

    private static DateTime? ApplyDate(DateTime? existing, DateOnly? value) =>
        existing.HasValue && DateOnly.FromDateTime(existing.Value) == value ? existing : AtMidnight(value);

    [HttpPost("invoices/from-shipment")]
    public async Task<IActionResult> CreateShipmentInvoice(AccountsPayableShipmentInvoiceRequest request, CancellationToken token)
    {
        var secret = configuration["AccountsPayable:PortalWriteKey"];
        if (string.IsNullOrWhiteSpace(secret))
            return Problem(title: "AP invoice creation is not configured.", statusCode: 503);
        var supplied = Request.Headers["X-AP-Write-Key"].ToString();
        if (!CryptographicOperations.FixedTimeEquals(Encoding.UTF8.GetBytes(secret), Encoding.UTF8.GetBytes(supplied)))
            return StatusCode(StatusCodes.Status403Forbidden);
        var actor = Request.Headers["X-AP-Operator"].ToString();
        if (string.IsNullOrWhiteSpace(actor) || actor.Length > 10 || actor.Any(char.IsControl))
            return Problem(title: "Your employee ID cannot be recorded in PLUS.", statusCode: 400);

        ValidateSmallDateTime(nameof(request.InvoiceDate), AtMidnight(request.InvoiceDate));
        ValidateSmallDateTime(nameof(request.PostDate), AtMidnight(request.PostDate));
        request.DueDate ??= DefaultDueDate(request.InvoiceDate);
        if (request.InvoiceDate is null) ModelState.AddModelError(nameof(request.InvoiceDate), "Invoice date is required.");
        if (request.DueDate is null) ModelState.AddModelError(nameof(request.DueDate), "Due date is required.");
        ValidateSmallDateTime(nameof(request.DueDate), AtMidnight(request.DueDate));
        if (request.DueDate < request.InvoiceDate)
            ModelState.AddModelError(nameof(request.DueDate), "Due date must be on or after the invoice date.");
        if (request.Lines.Any(line => line is null))
            return Problem(title: "Each charge needs a valid line.", statusCode: 400);
        var number = request.InvoiceNumber.Trim();
        if (number.Length > EdiInvoiceNumberLength)
            ModelState.AddModelError(nameof(request.InvoiceNumber), $"The invoice number must be {EdiInvoiceNumberLength} characters or fewer for EDI.");
        var decimals = request.Currency switch { "JPY" or "KRW" => 0, "USD" or "CAD" or "EUR" or "GBP" or "CNY" => 2, _ => -1 };
        if (decimals < 0) return Problem(title: "Select a supported invoice currency.", statusCode: 400);
        for (var index = 0; index < request.Lines.Length; index++)
        {
            var line = request.Lines[index];
            if (line.BillingCode.Trim().ToUpperInvariant().Length > EdiBillingCodeLength)
                ModelState.AddModelError($"Lines[{index}].BillingCode", $"Line {index + 1}: the billing code must be {EdiBillingCodeLength} characters or fewer for EDI.");
            ValidateSmallDateTime("G/L date", AtMidnight(line.PostDate));
            if (line.Amount is not (>= -1_000_000_000_000m and <= 1_000_000_000_000m))
                ModelState.AddModelError(nameof(line.Amount), "Charge amount is out of range.");
            else if (decimal.Round(line.Amount.Value, decimals) != line.Amount.Value)
                ModelState.AddModelError(nameof(line.Amount), "Charge amount has too many decimal places for the currency.");
        }
        if (!ModelState.IsValid) return ValidationProblem(ModelState);
        var total = request.Lines.Sum(line => line.Amount!.Value);
        if (total < 0 || total > 1_000_000_000_000m)
            return Problem(title: "The invoice total is out of range.", statusCode: 400);

        var id = request.SourceId;
        await using var transaction = await dbContext.Database.BeginTransactionAsync(IsolationLevel.Serializable, token);
        var shipmentExists = request.SourceTable switch
        {
            "T_OIHMAIN" => await dbContext.TOihmains.AnyAsync(shipment => shipment.FId == id, token),
            "T_OIMMAIN" => await dbContext.TOimmains.AnyAsync(shipment => shipment.FId == id, token),
            "T_AIHMAIN" => await dbContext.TAihmains.AnyAsync(shipment => shipment.FId == id, token),
            "T_AIMMAIN" => await dbContext.TAimmains.AnyAsync(shipment => shipment.FId == id, token),
            _ => false,
        };
        if (!shipmentExists) return Problem(title: "Select an existing shipment.", statusCode: 400);
        if (!await SelectableVendors().AnyAsync(company => company.FId == request.PayToCompanyId && company.FSname != "", token))
            return Problem(title: "Select an active PLUS vendor.", statusCode: 400);

        foreach (var code in request.Lines.Select(line => line.BillingCode.Trim().ToUpperInvariant()).Distinct())
        {
            if (!await dbContext.TCodecharges.AnyAsync(charge => charge.FAp == "1" && charge.FCode.ToUpper() == code, token))
                return Problem(title: $"Select an AP billing code: {code}.", statusCode: 400);
        }

        var normalizedNumber = number.ToUpperInvariant();
        if (number.Length > 0 && await dbContext.TAphds.FromSqlInterpolated(
            $"SELECT * FROM T_APHD WITH (UPDLOCK, HOLDLOCK) WHERE F_TBName = {request.SourceTable} AND F_TBID = {id}")
            .AnyAsync(invoice => invoice.FPayTo == request.PayToCompanyId && invoice.FInvoiceNo.ToUpper() == normalizedNumber, token))
            return Problem(title: "This vendor invoice number already exists on the selected shipment.", statusCode: 409);

        var header = new TAphd
        {
            FTbname = request.SourceTable, FTbid = id, FPayTo = request.PayToCompanyId, FInvoiceNo = number,
            FDescript = Clean(request.Description ?? request.Lines[0].Description),
            FInvoiceDate = AtMidnight(request.InvoiceDate), FPostDate = AtMidnight(request.PostDate),
            FDueDate = AtMidnight(request.DueDate), FCurrency = request.Currency,
            FTerms = CalculateTerms(request.InvoiceDate, request.DueDate) ?? 0,
            FInvoiceAmt = (double)total, FInvoiced = request.IsInvoiced ? "1" : "0",
            FU1id = actor, FU1date = DateTime.Now,
        };
        InitializeLegacyStrings(header);
        dbContext.TAphds.Add(header);
        await dbContext.SaveChangesAsync(token);
        var details = request.Lines.Select(charge => new TApdetail
        {
            FAphdid = header.FId, FStbname = "", FBillingCode = charge.BillingCode.Trim().ToUpperInvariant(),
            FDescription = charge.Description.Trim(), FAmount = (double)charge.Amount!.Value,
            FPostDate = AtMidnight(charge.PostDate),
        }).ToArray();
        dbContext.TApdetails.AddRange(details);
        await AddCreationHistoryAsync(header, details, token);
        await dbContext.SaveChangesAsync(token);
        await transaction.CommitAsync(token);
        return CreatedAtAction(nameof(GetInvoice), new { id = header.FId }, new { id = header.FId });
    }

    private async Task AddCreationHistoryAsync(TAphd header, TApdetail[] details, CancellationToken token)
    {
        var edi = new TEdiachd
        {
            FInvoId = header.FId, FInvoNo = header.FInvoiceNo, FCustId = header.FPayTo,
            FInvoType = "P", FRefNo = "Create", FAmount = header.FInvoiceAmt,
            FInvoDate = header.FInvoiceDate, FDueDate = header.FDueDate, FPostDate = header.FPostDate,
            FPostId = header.FU1id, FEdiId = header.FU1id, FEdiDate = header.FU1date,
        };
        InitializeLegacyStrings(edi);
        dbContext.TEdiachds.Add(edi);
        await dbContext.SaveChangesAsync(token);

        dbContext.TEdiacdetails.AddRange(details.Select((detail, index) => new TEdiacdetail
        {
            FEdihdid = edi.FId, FSeqno = index + 1, FCode = detail.FBillingCode,
            FDescription = ApEdiFormatting.Description(detail.FDescription), FAmount = detail.FAmount, FAcctNo = "",
        }));
        var memo = new TMemo
        {
            FTbname = HeaderTable, FTbid = header.FId, FTitle = "Update History",
            FContents = FormattableString.Invariant($"{header.FU1date:MM/dd/yyyy HH:mm} BY {header.FU1id}"),
        };
        InitializeLegacyStrings(memo);
        dbContext.TMemos.Add(memo);
    }

    [HttpPost("invoices")]
    [ProducesResponseType<AccountsPayableInvoiceDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<AccountsPayableInvoiceDto>> CreateInvoice(
        AccountsPayableInvoiceRequest request,
        CancellationToken cancellationToken)
    {
        await ValidateInvoiceRequest(request, cancellationToken);
        if (!ModelState.IsValid) return ValidationProblem(ModelState);

        var invoice = new TAphd();
        ApplyInvoiceRequest(invoice, request);
        InitializeLegacyStrings(invoice);
        invoice.FU1id = Clean(request.Operator);
        invoice.FU1date = DateTime.Now;
        dbContext.TAphds.Add(invoice);
        await dbContext.SaveChangesAsync(cancellationToken);
        return CreatedAtAction(nameof(GetInvoice), new { id = invoice.FId }, await GetInvoiceDto(invoice.FId, cancellationToken));
    }

    [HttpPut("invoices/{id:int}")]
    [ProducesResponseType<AccountsPayableInvoiceDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<AccountsPayableInvoiceDto>> UpdateInvoice(
        int id,
        AccountsPayableInvoiceRequest request,
        CancellationToken cancellationToken)
    {
        await ValidateInvoiceRequest(request, cancellationToken);
        if (!ModelState.IsValid) return ValidationProblem(ModelState);

        var invoice = await dbContext.TAphds.FindAsync([id], cancellationToken);
        if (invoice is null) return NotFound();
        ApplyInvoiceRequest(invoice, request);
        invoice.FU2id = Clean(request.Operator);
        invoice.FU2date = DateTime.Now;
        await dbContext.SaveChangesAsync(cancellationToken);
        return Ok(await GetInvoiceDto(id, cancellationToken));
    }

    [HttpDelete("invoices/{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> DeleteInvoice(int id, CancellationToken cancellationToken)
    {
        var invoice = await dbContext.TAphds.FindAsync([id], cancellationToken);
        if (invoice is null) return NotFound();

        var lines = await dbContext.TApdetails.CountAsync(item => item.FAphdid == id, cancellationToken);
        var payments = await dbContext.TDepodetails.CountAsync(
            item => item.FTbname == HeaderTable && item.FTbid == id, cancellationToken);
        var journals = await dbContext.TSliphds.CountAsync(
            item => item.FTbname == HeaderTable && item.FTbid == id, cancellationToken);
        if (lines + payments + journals > 0)
        {
            return ConflictWithDependencies(
                "The payable invoice cannot be deleted while line, payment, or journal records exist.",
                new { lines, paymentAllocations = payments, journals });
        }

        dbContext.TAphds.Remove(invoice);
        await dbContext.SaveChangesAsync(cancellationToken);
        return NoContent();
    }

    [HttpGet("invoices/{invoiceId:int}/lines")]
    [ProducesResponseType<PagedResponse<AccountsPayableInvoiceLineDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PagedResponse<AccountsPayableInvoiceLineDto>>> GetLines(
        int invoiceId,
        [FromQuery] string? search,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 25,
        CancellationToken cancellationToken = default)
    {
        if (!await dbContext.TAphds.AnyAsync(item => item.FId == invoiceId, cancellationToken)) return NotFound();
        (page, pageSize) = NormalizePaging(page, pageSize);
        var query = dbContext.TApdetails.AsNoTracking().Where(line => line.FAphdid == invoiceId);
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(line => line.FBillingCode.Contains(term) || line.FDescription.Contains(term));
        }

        var totalCount = await query.CountAsync(cancellationToken);
        var firstRow = ((page - 1) * pageSize) + 1;
        var lastRow = page * pageSize;
        var items = await ProjectLines(CreateLinePageQuery(invoiceId, search, firstRow, lastRow).OrderBy(line => line.FId))
            .ToListAsync(cancellationToken);
        return Ok(ToPagedResponse(items, page, pageSize, totalCount));
    }

    [HttpGet("lines/{id:int}")]
    [ProducesResponseType<AccountsPayableInvoiceLineDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<AccountsPayableInvoiceLineDto>> GetLine(int id, CancellationToken cancellationToken)
    {
        var line = await GetLineDto(id, cancellationToken);
        return line is null ? NotFound() : Ok(line);
    }

    [HttpPost("invoices/{invoiceId:int}/lines")]
    [ProducesResponseType<AccountsPayableInvoiceLineDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<AccountsPayableInvoiceLineDto>> CreateLine(
        int invoiceId,
        AccountsPayableInvoiceLineRequest request,
        CancellationToken cancellationToken)
    {
        ValidateSmallDateTime(nameof(request.PostDate), request.PostDate);
        if (!ModelState.IsValid) return ValidationProblem(ModelState);
        if (!await dbContext.TAphds.AnyAsync(item => item.FId == invoiceId, cancellationToken))
            return NotFound(new ProblemDetails { Title = "Accounts payable invoice not found." });

        var line = new TApdetail { FAphdid = invoiceId };
        ApplyLineRequest(line, request);
        InitializeLegacyStrings(line);
        dbContext.TApdetails.Add(line);
        await dbContext.SaveChangesAsync(cancellationToken);
        return CreatedAtAction(nameof(GetLine), new { id = line.FId }, await GetLineDto(line.FId, cancellationToken));
    }

    [HttpPut("lines/{id:int}")]
    [ProducesResponseType<AccountsPayableInvoiceLineDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<AccountsPayableInvoiceLineDto>> UpdateLine(
        int id,
        AccountsPayableInvoiceLineRequest request,
        CancellationToken cancellationToken)
    {
        ValidateSmallDateTime(nameof(request.PostDate), request.PostDate);
        if (!ModelState.IsValid) return ValidationProblem(ModelState);
        var line = await dbContext.TApdetails.FindAsync([id], cancellationToken);
        if (line is null) return NotFound();
        ApplyLineRequest(line, request);
        await dbContext.SaveChangesAsync(cancellationToken);
        return Ok(await GetLineDto(id, cancellationToken));
    }

    [HttpDelete("lines/{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> DeleteLine(int id, CancellationToken cancellationToken)
    {
        var line = await dbContext.TApdetails.FindAsync([id], cancellationToken);
        if (line is null) return NotFound();
        var journalLines = await dbContext.TSlipdetails.CountAsync(
            item => item.FStbname == DetailTable && item.FStbid == id, cancellationToken);
        if (journalLines > 0)
            return ConflictWithDependencies("The payable line cannot be deleted while journal lines reference it.", new { journalLines });

        dbContext.TApdetails.Remove(line);
        await dbContext.SaveChangesAsync(cancellationToken);
        return NoContent();
    }

    private IQueryable<AccountsPayableInvoiceDto> ProjectInvoices(IQueryable<TAphd> query) =>
        query.Select(invoice => new AccountsPayableInvoiceDto(
            invoice.FId, invoice.FTbname, invoice.FTbid, invoice.FPayTo,
            dbContext.TCompanies.Where(company => company.FId == invoice.FPayTo).Select(company => company.FSname).FirstOrDefault() ?? string.Empty,
            invoice.FDescript, invoice.FInvoiceNo, invoice.FInvoiceDate, invoice.FPostDate,
            invoice.FDueDate ?? (invoice.FInvoiceDate.HasValue && invoice.FInvoiceDate <= SmallDateTimeMaximum.AddDays(-30)
                ? invoice.FInvoiceDate.Value.AddDays(30) : null),
            invoice.FInvoiceAmt, invoice.FPaidAmt, invoice.FInvoiceAmt - invoice.FPaidAmt, invoice.FCurrency,
            invoice.FDueDate == null && invoice.FInvoiceDate != null ? 30 : invoice.FTerms, invoice.FCheckNo, invoice.FPaidDate, invoice.FInvoiced == "1" || invoice.FInvoiced == "Y",
            invoice.FBlock == "1" || invoice.FBlock == "Y",
            dbContext.TApdetails.Count(line => line.FAphdid == invoice.FId),
            dbContext.TDepodetails.Count(item => item.FTbname == HeaderTable && item.FTbid == invoice.FId),
            dbContext.TSliphds.Count(item => item.FTbname == HeaderTable && item.FTbid == invoice.FId),
            invoice.FU1id));

    private IQueryable<AccountsPayableInvoiceLineDto> ProjectLines(IQueryable<TApdetail> query) =>
        query.Select(line => new AccountsPayableInvoiceLineDto(
            line.FId, line.FAphdid, line.FStbname, line.FStbid, line.FBillingCode, line.FDescription,
            line.FAmount, line.FExpAmount, line.FPostDate,
            dbContext.TSlipdetails.Count(item => item.FStbname == DetailTable && item.FStbid == line.FId)));

    private Task<AccountsPayableInvoiceDto?> GetInvoiceDto(int id, CancellationToken token) =>
        ProjectInvoices(dbContext.TAphds.AsNoTracking().Where(item => item.FId == id)).SingleOrDefaultAsync(token);

    private Task<AccountsPayableInvoiceLineDto?> GetLineDto(int id, CancellationToken token) =>
        ProjectLines(dbContext.TApdetails.AsNoTracking().Where(item => item.FId == id)).SingleOrDefaultAsync(token);

    private IQueryable<TAphd> CreateInvoicePageQuery(string? search, string? invoiceNumber, string? vendor, string? userName,
        DateTime? startDate, DateTime? endDate)
    {
        var query = dbContext.TAphds.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(invoice => invoice.FInvoiceNo.Contains(term) ||
                invoice.FDescript.Contains(term) || invoice.FCheckNo.Contains(term));
        }
        if (!string.IsNullOrWhiteSpace(invoiceNumber))
        {
            var number = invoiceNumber.Trim();
            query = query.Where(invoice => invoice.FInvoiceNo.Contains(number));
        }
        if (!string.IsNullOrWhiteSpace(vendor))
        {
            var name = vendor.Trim();
            query = query.Where(invoice => dbContext.TCompanies.Any(company =>
                company.FId == invoice.FPayTo && company.FSname.Contains(name)));
        }
        if (startDate.HasValue) query = query.Where(invoice => invoice.FPostDate >= startDate);
        if (endDate.HasValue) query = query.Where(invoice => invoice.FPostDate < endDate);
        if (!string.IsNullOrWhiteSpace(userName))
        {
            var creator = userName.Trim().ToUpperInvariant();
            query = query.Where(invoice => invoice.FU1id.ToUpper() == creator);
        }
        return query;
    }

    private IQueryable<TApdetail> CreateLinePageQuery(int invoiceId, string? search, int firstRow, int lastRow)
    {
        if (string.IsNullOrWhiteSpace(search))
            return dbContext.TApdetails.FromSqlInterpolated($"""
                SELECT page.* FROM (
                    SELECT source.*, ROW_NUMBER() OVER (ORDER BY source.F_ID) AS __RowNumber
                    FROM T_APDETAIL AS source WHERE source.F_APHDID = {invoiceId}
                ) AS page WHERE page.__RowNumber BETWEEN {firstRow} AND {lastRow}
                """).AsNoTracking();
        var pattern = $"%{EscapeLikePattern(search.Trim())}%";
        return dbContext.TApdetails.FromSqlInterpolated($"""
            SELECT page.* FROM (
                SELECT source.*, ROW_NUMBER() OVER (ORDER BY source.F_ID) AS __RowNumber
                FROM T_APDETAIL AS source
                WHERE source.F_APHDID = {invoiceId}
                  AND (source.F_BillingCode LIKE {pattern} OR source.F_Description LIKE {pattern})
            ) AS page WHERE page.__RowNumber BETWEEN {firstRow} AND {lastRow}
            """).AsNoTracking();
    }

    private async Task ValidateInvoiceRequest(AccountsPayableInvoiceRequest request, CancellationToken token)
    {
        ValidateSmallDateTime(nameof(request.InvoiceDate), request.InvoiceDate);
        ValidateSmallDateTime(nameof(request.PostDate), request.PostDate);
        if (!request.DueDate.HasValue && request.InvoiceDate.HasValue && request.InvoiceDate.Value <= DateTime.MaxValue.AddDays(-30))
            request.DueDate = request.InvoiceDate.Value.Date.AddDays(30);
        if (!request.InvoiceDate.HasValue) ModelState.AddModelError(nameof(request.InvoiceDate), "Invoice date is required.");
        if (!request.DueDate.HasValue) ModelState.AddModelError(nameof(request.DueDate), "Due date is required.");
        ValidateSmallDateTime(nameof(request.DueDate), request.DueDate);
        ValidateSmallDateTime(nameof(request.PaidDate), request.PaidDate);
        if (request.InvoiceDate.HasValue && request.DueDate.HasValue && request.DueDate < request.InvoiceDate)
            ModelState.AddModelError(nameof(request.DueDate), "Due date must be on or after the invoice date.");
        if (request.PaidAmount > request.InvoiceAmount)
            ModelState.AddModelError(nameof(request.PaidAmount), "Paid amount cannot exceed the invoice amount.");
        if (request.PayToCompanyId > 0 && !await dbContext.TCompanies.AnyAsync(item => item.FId == request.PayToCompanyId, token))
            ModelState.AddModelError(nameof(request.PayToCompanyId), "Pay-to company does not exist.");
    }

    private static void ApplyInvoiceRequest(TAphd invoice, AccountsPayableInvoiceRequest request)
    {
        invoice.FTbname = Clean(request.SourceTable); invoice.FTbid = request.SourceId; invoice.FPayTo = request.PayToCompanyId;
        invoice.FDescript = Clean(request.Description); invoice.FInvoiceNo = request.InvoiceNumber.Trim(); invoice.FInvoiceDate = request.InvoiceDate;
        invoice.FPostDate = request.PostDate; invoice.FDueDate = request.DueDate; invoice.FInvoiceAmt = request.InvoiceAmount;
        invoice.FPaidAmt = request.PaidAmount; invoice.FCurrency = request.Currency.Trim().ToUpperInvariant(); invoice.FTerms = request.InvoiceDate.HasValue && request.DueDate.HasValue ? (request.DueDate.Value.Date - request.InvoiceDate.Value.Date).Days : request.Terms;
        invoice.FCheckNo = Clean(request.CheckNumber); invoice.FPaidDate = request.PaidDate; invoice.FInvoiced = request.IsInvoiced ? "Y" : string.Empty;
        invoice.FPrimary = request.IsPrimary ? "Y" : string.Empty; invoice.FBlock = request.IsBlocked ? "Y" : string.Empty; invoice.FContainerid = request.ContainerId;
    }

    private static void ApplyLineRequest(TApdetail line, AccountsPayableInvoiceLineRequest request)
    {
        line.FStbname = Clean(request.SourceTable); line.FStbid = request.SourceId; line.FBillingCode = request.BillingCode.Trim();
        line.FDescription = Clean(request.Description); line.FAmount = request.Amount; line.FExpAmount = request.ExpenseAmount; line.FPostDate = request.PostDate;
    }

    private void ValidateSmallDateTime(string field, DateTime? value)
    {
        if (value.HasValue && (value < SmallDateTimeMinimum || value > SmallDateTimeMaximum))
            ModelState.AddModelError(field, "Date must be within the SQL smalldatetime range (1900-01-01 through 2079-06-06).");
    }

    private IActionResult ConflictWithDependencies(string detail, object dependencies)
    {
        var problem = new ProblemDetails { Title = "Dependent records exist.", Detail = detail, Status = StatusCodes.Status409Conflict };
        problem.Extensions["dependencies"] = dependencies;
        return Conflict(problem);
    }

    private static void InitializeLegacyStrings<T>(T entity)
    {
        foreach (var property in typeof(T).GetProperties().Where(property => property.PropertyType == typeof(string) && property.GetValue(entity) is null))
            property.SetValue(entity, string.Empty);
    }

    private static string Clean(string? value) => value?.Trim() ?? string.Empty;
    private static string EscapeLikePattern(string value) => value.Replace("[", "[[]").Replace("%", "[%]").Replace("_", "[_]");
    private static (int Page, int PageSize) NormalizePaging(int page, int pageSize) => (Math.Max(page, 1), Math.Clamp(pageSize, 1, MaximumPageSize));
    private static PagedResponse<T> ToPagedResponse<T>(IReadOnlyList<T> items, int page, int pageSize, int totalCount) =>
        new(items, page, pageSize, totalCount, (int)Math.Ceiling(totalCount / (double)pageSize));
}
