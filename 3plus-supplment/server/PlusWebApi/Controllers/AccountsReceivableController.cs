using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PlusWebApi.Contracts.AccountsReceivable;
using PlusWebApi.Contracts.Common;
using PlusWebApi.Data;
using PlusWebApi.Models;

namespace PlusWebApi.Controllers;

[ApiController]
[Route("api/accounts-receivable")]
public sealed class AccountsReceivableController(PlusDbContext dbContext) : ControllerBase
{
    private const int MaximumPageSize = 100;
    private const string InvoiceTableName = "T_INVOHD";
    private const string InvoiceLineTableName = "T_INVODETAIL";
    private static readonly DateTime SmallDateTimeMinimum = new(1900, 1, 1);
    private static readonly DateTime SmallDateTimeMaximum = new(2079, 6, 6, 23, 59, 59);

    [HttpGet("invoices")]
    [ProducesResponseType<PagedResponse<AccountsReceivableInvoiceDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResponse<AccountsReceivableInvoiceDto>>> GetInvoices(
        [FromQuery] string? search,
        [FromQuery] string? invoiceNumber,
        [FromQuery] string? customerName,
        [FromQuery] string? userName,
        [FromQuery] DateOnly? invoiceFrom,
        [FromQuery] DateOnly? invoiceTo,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 25,
        CancellationToken cancellationToken = default)
    {
        (page, pageSize) = NormalizePaging(page, pageSize);
        if ((invoiceFrom.HasValue && invoiceTo.HasValue && invoiceFrom > invoiceTo) ||
            (invoiceFrom is { Year: < 1900 or > 2079 }) || (invoiceTo is { Year: < 1900 or > 2079 }))
            return BadRequest(new ProblemDetails { Title = "Enter a valid invoice date range." });

        var query = dbContext.TInvohds.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(invoice =>
                invoice.FInvoiceNo.Contains(term) ||
                invoice.FYourRef.Contains(term) ||
                invoice.FCheckNo.Contains(term));
        }
        if (!string.IsNullOrWhiteSpace(invoiceNumber))
        {
            var number = invoiceNumber.Trim();
            query = query.Where(invoice => invoice.FInvoiceNo.Contains(number));
        }
        if (!string.IsNullOrWhiteSpace(customerName))
        {
            var name = customerName.Trim();
            query = query.Where(invoice => dbContext.TCompanies.Any(company =>
                company.FId == invoice.FBillTo && company.FSname.Contains(name)));
        }
        if (!string.IsNullOrWhiteSpace(userName))
        {
            var creator = userName.Trim().ToUpperInvariant();
            query = query.Where(invoice => invoice.FU1id.ToUpper() == creator);
        }
        if (invoiceFrom.HasValue)
        {
            var from = invoiceFrom.Value.ToDateTime(TimeOnly.MinValue);
            query = query.Where(invoice => invoice.FInvoiceDate >= from);
        }
        if (invoiceTo.HasValue)
        {
            var until = invoiceTo.Value.ToDateTime(TimeOnly.MinValue).AddDays(1);
            query = query.Where(invoice => invoice.FInvoiceDate < until);
        }
        var totalCount = await query.CountAsync(cancellationToken);
        var offset = ((long)page - 1) * pageSize;
        if (offset >= totalCount) return Ok(ToPagedResponse<AccountsReceivableInvoiceDto>([], page, pageSize, totalCount));

        var priorIds = query.OrderByDescending(invoice => invoice.FPostDate).ThenByDescending(invoice => invoice.FId)
            .Take((int)offset).Select(invoice => invoice.FId);
        var selected = query.Where(invoice => !priorIds.Contains(invoice.FId))
            .OrderByDescending(invoice => invoice.FPostDate).ThenByDescending(invoice => invoice.FId).Take(pageSize);
        var items = await ProjectInvoices(selected)
            .ToListAsync(cancellationToken);

        return Ok(ToPagedResponse(items, page, pageSize, totalCount));
    }

    [HttpGet("invoices/{id:int}")]
    [ProducesResponseType<AccountsReceivableInvoiceDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<AccountsReceivableInvoiceDto>> GetInvoice(
        int id,
        CancellationToken cancellationToken)
    {
        var invoice = await GetInvoiceDto(id, cancellationToken);
        return invoice is null ? NotFound() : Ok(invoice);
    }

    [HttpPost("invoices")]
    [ProducesResponseType<AccountsReceivableInvoiceDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<AccountsReceivableInvoiceDto>> CreateInvoice(
        AccountsReceivableInvoiceRequest request,
        CancellationToken cancellationToken)
    {
        await ValidateInvoiceRequest(request, cancellationToken);
        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }

        var invoice = new TInvohd();
        ApplyInvoiceRequest(invoice, request);
        InitializeLegacyStrings(invoice);
        invoice.FU1date = DateTime.Now;
        invoice.FU1id = Clean(request.Operator);

        dbContext.TInvohds.Add(invoice);
        await dbContext.SaveChangesAsync(cancellationToken);
        var result = await GetInvoiceDto(invoice.FId, cancellationToken);
        return CreatedAtAction(nameof(GetInvoice), new { id = invoice.FId }, result);
    }

    [HttpPut("invoices/{id:int}")]
    [ProducesResponseType<AccountsReceivableInvoiceDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<AccountsReceivableInvoiceDto>> UpdateInvoice(
        int id,
        AccountsReceivableInvoiceRequest request,
        CancellationToken cancellationToken)
    {
        await ValidateInvoiceRequest(request, cancellationToken);
        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }

        var invoice = await dbContext.TInvohds.FindAsync([id], cancellationToken);
        if (invoice is null)
        {
            return NotFound();
        }

        ApplyInvoiceRequest(invoice, request);
        invoice.FU2date = DateTime.Now;
        invoice.FU2id = Clean(request.Operator);
        await dbContext.SaveChangesAsync(cancellationToken);
        return Ok(await GetInvoiceDto(id, cancellationToken));
    }

    [HttpDelete("invoices/{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> DeleteInvoice(int id, CancellationToken cancellationToken)
    {
        var invoice = await dbContext.TInvohds.FindAsync([id], cancellationToken);
        if (invoice is null)
        {
            return NotFound();
        }

        var lineCount = await dbContext.TInvodetails.CountAsync(item => item.FInvohdid == id, cancellationToken);
        var paymentAllocationCount = await dbContext.TDepodetails.CountAsync(
            item => item.FTbname == InvoiceTableName && item.FTbid == id,
            cancellationToken);
        var journalCount = await dbContext.TSliphds.CountAsync(
            item => item.FTbname == InvoiceTableName && item.FTbid == id,
            cancellationToken);

        if (lineCount + paymentAllocationCount + journalCount > 0)
        {
            return ConflictWithDependencies(
                "The invoice cannot be deleted while line, payment, or journal records exist.",
                new { lines = lineCount, paymentAllocations = paymentAllocationCount, journals = journalCount });
        }

        dbContext.TInvohds.Remove(invoice);
        await dbContext.SaveChangesAsync(cancellationToken);
        return NoContent();
    }

    [HttpGet("invoices/{invoiceId:int}/lines")]
    [ProducesResponseType<PagedResponse<AccountsReceivableInvoiceLineDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PagedResponse<AccountsReceivableInvoiceLineDto>>> GetInvoiceLines(
        int invoiceId,
        [FromQuery] string? search,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 25,
        CancellationToken cancellationToken = default)
    {
        if (!await dbContext.TInvohds.AnyAsync(item => item.FId == invoiceId, cancellationToken))
        {
            return NotFound();
        }

        (page, pageSize) = NormalizePaging(page, pageSize);
        var query = dbContext.TInvodetails.AsNoTracking().Where(line => line.FInvohdid == invoiceId);
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(line => line.FBillingCode.Contains(term) || line.FDescription.Contains(term));
        }

        var totalCount = await query.CountAsync(cancellationToken);
        var firstRow = ((page - 1) * pageSize) + 1;
        var lastRow = page * pageSize;
        var pageQuery = CreateInvoiceLinePageQuery(invoiceId, search, firstRow, lastRow);
        var items = await ProjectInvoiceLines(pageQuery.OrderBy(line => line.FId)).ToListAsync(cancellationToken);
        return Ok(ToPagedResponse(items, page, pageSize, totalCount));
    }

    [HttpGet("lines/{id:int}")]
    [ProducesResponseType<AccountsReceivableInvoiceLineDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<AccountsReceivableInvoiceLineDto>> GetInvoiceLine(
        int id,
        CancellationToken cancellationToken)
    {
        var line = await GetInvoiceLineDto(id, cancellationToken);
        return line is null ? NotFound() : Ok(line);
    }

    [HttpPost("invoices/{invoiceId:int}/lines")]
    [ProducesResponseType<AccountsReceivableInvoiceLineDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<AccountsReceivableInvoiceLineDto>> CreateInvoiceLine(
        int invoiceId,
        AccountsReceivableInvoiceLineRequest request,
        CancellationToken cancellationToken)
    {
        if (!await dbContext.TInvohds.AnyAsync(item => item.FId == invoiceId, cancellationToken))
        {
            return NotFound(new ProblemDetails { Title = "Accounts receivable invoice not found." });
        }

        var line = new TInvodetail { FInvohdid = invoiceId };
        ApplyInvoiceLineRequest(line, request);
        InitializeLegacyStrings(line);
        dbContext.TInvodetails.Add(line);
        await dbContext.SaveChangesAsync(cancellationToken);
        var result = await GetInvoiceLineDto(line.FId, cancellationToken);
        return CreatedAtAction(nameof(GetInvoiceLine), new { id = line.FId }, result);
    }

    [HttpPut("lines/{id:int}")]
    [ProducesResponseType<AccountsReceivableInvoiceLineDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<AccountsReceivableInvoiceLineDto>> UpdateInvoiceLine(
        int id,
        AccountsReceivableInvoiceLineRequest request,
        CancellationToken cancellationToken)
    {
        var line = await dbContext.TInvodetails.FindAsync([id], cancellationToken);
        if (line is null)
        {
            return NotFound();
        }

        ApplyInvoiceLineRequest(line, request);
        await dbContext.SaveChangesAsync(cancellationToken);
        return Ok(await GetInvoiceLineDto(id, cancellationToken));
    }

    [HttpDelete("lines/{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> DeleteInvoiceLine(int id, CancellationToken cancellationToken)
    {
        var line = await dbContext.TInvodetails.FindAsync([id], cancellationToken);
        if (line is null)
        {
            return NotFound();
        }

        var journalLineCount = await dbContext.TSlipdetails.CountAsync(
            item => item.FStbname == InvoiceLineTableName && item.FStbid == id,
            cancellationToken);
        if (journalLineCount > 0)
        {
            return ConflictWithDependencies(
                "The invoice line cannot be deleted while journal lines reference it.",
                new { journalLines = journalLineCount });
        }

        dbContext.TInvodetails.Remove(line);
        await dbContext.SaveChangesAsync(cancellationToken);
        return NoContent();
    }

    private IQueryable<AccountsReceivableInvoiceDto> ProjectInvoices(IQueryable<TInvohd> query) =>
        query.Select(invoice => new AccountsReceivableInvoiceDto(
            invoice.FId,
            invoice.FTbname,
            invoice.FTbid,
            invoice.FBillTo,
            dbContext.TCompanies
                .Where(company => company.FId == invoice.FBillTo)
                .Select(company => company.FSname)
                .FirstOrDefault() ?? string.Empty,
            invoice.FShipTo,
            invoice.FInvoiceNo,
            invoice.FInvoiceDate,
            invoice.FPostDate,
            invoice.FDueDate,
            invoice.FInvoiceAmt,
            invoice.FPaidAmt,
            invoice.FInvoiceAmt - invoice.FPaidAmt,
            invoice.FCurrency,
            invoice.FTerms,
            invoice.FCheckNo,
            invoice.FPaidDate,
            invoice.FYourRef,
            dbContext.TInvodetails.Count(line => line.FInvohdid == invoice.FId),
            dbContext.TDepodetails.Count(allocation =>
                allocation.FTbname == InvoiceTableName && allocation.FTbid == invoice.FId),
            dbContext.TSliphds.Count(journal =>
                journal.FTbname == InvoiceTableName && journal.FTbid == invoice.FId),
            invoice.FU1id));

    private IQueryable<AccountsReceivableInvoiceLineDto> ProjectInvoiceLines(IQueryable<TInvodetail> query) =>
        query.Select(line => new AccountsReceivableInvoiceLineDto(
            line.FId,
            line.FInvohdid,
            line.FStbname,
            line.FStbid,
            line.FBillingCode,
            line.FDescription,
            line.FRate,
            line.FQty,
            line.FAmount,
            dbContext.TSlipdetails.Count(journalLine =>
                journalLine.FStbname == InvoiceLineTableName && journalLine.FStbid == line.FId)));

    private Task<AccountsReceivableInvoiceDto?> GetInvoiceDto(int id, CancellationToken cancellationToken) =>
        ProjectInvoices(dbContext.TInvohds.AsNoTracking().Where(invoice => invoice.FId == id))
            .SingleOrDefaultAsync(cancellationToken);

    private Task<AccountsReceivableInvoiceLineDto?> GetInvoiceLineDto(int id, CancellationToken cancellationToken) =>
        ProjectInvoiceLines(dbContext.TInvodetails.AsNoTracking().Where(line => line.FId == id))
            .SingleOrDefaultAsync(cancellationToken);

    private IQueryable<TInvodetail> CreateInvoiceLinePageQuery(
        int invoiceId,
        string? search,
        int firstRow,
        int lastRow)
    {
        if (string.IsNullOrWhiteSpace(search))
        {
            return dbContext.TInvodetails.FromSqlInterpolated($"""
                SELECT page.* FROM (
                    SELECT source.*, ROW_NUMBER() OVER (ORDER BY source.F_ID) AS __RowNumber
                    FROM T_INVODETAIL AS source WHERE source.F_INVOHDID = {invoiceId}
                ) AS page WHERE page.__RowNumber BETWEEN {firstRow} AND {lastRow}
                """).AsNoTracking();
        }

        var pattern = $"%{EscapeLikePattern(search.Trim())}%";
        return dbContext.TInvodetails.FromSqlInterpolated($"""
            SELECT page.* FROM (
                SELECT source.*, ROW_NUMBER() OVER (ORDER BY source.F_ID) AS __RowNumber
                FROM T_INVODETAIL AS source
                WHERE source.F_INVOHDID = {invoiceId}
                  AND (source.F_BillingCode LIKE {pattern} OR source.F_Description LIKE {pattern})
            ) AS page WHERE page.__RowNumber BETWEEN {firstRow} AND {lastRow}
            """).AsNoTracking();
    }

    private async Task ValidateInvoiceRequest(
        AccountsReceivableInvoiceRequest request,
        CancellationToken cancellationToken)
    {
        ValidateSmallDateTime(nameof(request.InvoiceDate), request.InvoiceDate);
        ValidateSmallDateTime(nameof(request.PostDate), request.PostDate);
        ValidateSmallDateTime(nameof(request.DueDate), request.DueDate);
        ValidateSmallDateTime(nameof(request.PaidDate), request.PaidDate);

        if (request.InvoiceDate.HasValue && request.DueDate.HasValue && request.DueDate < request.InvoiceDate)
        {
            ModelState.AddModelError(nameof(request.DueDate), "Due date must be on or after the invoice date.");
        }

        if (request.PaidAmount > request.InvoiceAmount && request.InvoiceAmount >= 0)
        {
            ModelState.AddModelError(nameof(request.PaidAmount), "Paid amount cannot exceed the invoice amount.");
        }

        if (request.BillToCompanyId > 0 &&
            !await dbContext.TCompanies.AnyAsync(company => company.FId == request.BillToCompanyId, cancellationToken))
        {
            ModelState.AddModelError(nameof(request.BillToCompanyId), "Bill-to company does not exist.");
        }

        if (request.ShipToCompanyId > 0 &&
            !await dbContext.TCompanies.AnyAsync(company => company.FId == request.ShipToCompanyId, cancellationToken))
        {
            ModelState.AddModelError(nameof(request.ShipToCompanyId), "Ship-to company does not exist.");
        }
    }

    private static void ApplyInvoiceRequest(TInvohd invoice, AccountsReceivableInvoiceRequest request)
    {
        invoice.FTbname = Clean(request.SourceTable);
        invoice.FTbid = request.SourceId;
        invoice.FBillTo = request.BillToCompanyId;
        invoice.FShipTo = request.ShipToCompanyId;
        invoice.FInvoiceNo = request.InvoiceNumber.Trim();
        invoice.FInvoiceDate = request.InvoiceDate;
        invoice.FPostDate = request.PostDate;
        invoice.FDueDate = request.DueDate;
        invoice.FInvoiceAmt = request.InvoiceAmount;
        invoice.FPaidAmt = request.PaidAmount;
        invoice.FCurrency = request.Currency.Trim().ToUpperInvariant();
        invoice.FTerms = request.Terms;
        invoice.FCheckNo = Clean(request.CheckNumber);
        invoice.FPaidDate = request.PaidDate;
        invoice.FYourRef = Clean(request.CustomerReference);
        invoice.FDefaultRate = request.DefaultExchangeRate;
        invoice.FPrimary = request.IsPrimary ? "Y" : string.Empty;
        invoice.FMultiNameId = request.MultiNameId;
    }

    private static void ApplyInvoiceLineRequest(TInvodetail line, AccountsReceivableInvoiceLineRequest request)
    {
        line.FStbname = Clean(request.SourceTable);
        line.FStbid = request.SourceId;
        line.FBillingCode = request.BillingCode.Trim();
        line.FDescription = Clean(request.Description);
        line.FRate = request.Rate;
        line.FQty = request.Quantity;
        line.FAmount = request.Amount;
    }

    private void ValidateSmallDateTime(string field, DateTime? value)
    {
        if (value.HasValue && (value < SmallDateTimeMinimum || value > SmallDateTimeMaximum))
        {
            ModelState.AddModelError(field, "Date must be within the SQL smalldatetime range (1900-01-01 through 2079-06-06).");
        }
    }

    private IActionResult ConflictWithDependencies(string detail, object dependencies)
    {
        var problem = new ProblemDetails
        {
            Title = "Dependent records exist.",
            Detail = detail,
            Status = StatusCodes.Status409Conflict
        };
        problem.Extensions["dependencies"] = dependencies;
        return Conflict(problem);
    }

    private static void InitializeLegacyStrings<T>(T entity)
    {
        foreach (var property in typeof(T).GetProperties().Where(property => property.PropertyType == typeof(string)))
        {
            if (property.GetValue(entity) is null)
            {
                property.SetValue(entity, string.Empty);
            }
        }
    }

    private static string Clean(string? value) => value?.Trim() ?? string.Empty;

    private static string EscapeLikePattern(string value) =>
        value.Replace("[", "[[]").Replace("%", "[%]").Replace("_", "[_]");

    private static (int Page, int PageSize) NormalizePaging(int page, int pageSize) =>
        (Math.Max(page, 1), Math.Clamp(pageSize, 1, MaximumPageSize));

    private static PagedResponse<T> ToPagedResponse<T>(IReadOnlyList<T> items, int page, int pageSize, int totalCount) =>
        new(items, page, pageSize, totalCount, (int)Math.Ceiling(totalCount / (double)pageSize));
}
