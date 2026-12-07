using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PlusWebApi.Contracts.Common;
using PlusWebApi.Contracts.CreditDebit;
using PlusWebApi.Data;
using PlusWebApi.Models;

namespace PlusWebApi.Controllers;

[ApiController]
[Route("api/credit-debit-memos")]
public sealed partial class CreditDebitMemosController(PlusDbContext dbContext) : ControllerBase
{
    private const int MaximumPageSize = 100;
    private const string HeaderTable = "T_CRDBHD";
    private const string DetailTable = "T_CRDBDETAIL";
    private static readonly DateTime SmallDateTimeMinimum = new(1900, 1, 1);
    private static readonly DateTime SmallDateTimeMaximum = new(2079, 6, 6, 23, 59, 59);

    [HttpGet("memos")]
    [ProducesResponseType<PagedResponse<CreditDebitMemoDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResponse<CreditDebitMemoDto>>> GetMemos(
        [FromQuery] string? search,
        [FromQuery] string? memoNumber,
        [FromQuery] string? agentName,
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

        var query = dbContext.TCrdbhds.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(memo => memo.FCrDbNo.Contains(term) || memo.FYourRef.Contains(term) || memo.FCheckNo.Contains(term));
        }
        if (!string.IsNullOrWhiteSpace(memoNumber))
        {
            var number = memoNumber.Trim();
            query = query.Where(memo => memo.FCrDbNo.Contains(number));
        }
        if (!string.IsNullOrWhiteSpace(agentName))
        {
            var name = agentName.Trim();
            query = query.Where(memo => dbContext.TCompanies.Any(company =>
                company.FId == memo.FAgent && company.FSname.Contains(name)));
        }
        if (!string.IsNullOrWhiteSpace(userName))
        {
            var creator = userName.Trim().ToUpperInvariant();
            query = query.Where(memo => memo.FU1id.ToUpper() == creator);
        }
        if (startDate.HasValue)
        {
            var from = startDate.Value.ToDateTime(TimeOnly.MinValue);
            query = query.Where(memo => memo.FPostDate >= from);
        }
        if (endDate.HasValue)
        {
            var until = endDate.Value.ToDateTime(TimeOnly.MinValue).AddDays(1);
            query = query.Where(memo => memo.FPostDate < until);
        }
        var totalCount = await query.CountAsync(cancellationToken);
        var offset = ((long)page - 1) * pageSize;
        if (offset >= totalCount) return Ok(ToPagedResponse<CreditDebitMemoDto>([], page, pageSize, totalCount));

        var priorIds = query.OrderByDescending(memo => memo.FPostDate).ThenByDescending(memo => memo.FId)
            .Take((int)offset).Select(memo => memo.FId);
        var selected = query.Where(memo => !priorIds.Contains(memo.FId))
            .OrderByDescending(memo => memo.FPostDate).ThenByDescending(memo => memo.FId).Take(pageSize);
        var items = await ProjectMemos(selected)
            .ToListAsync(cancellationToken);
        return Ok(ToPagedResponse(items, page, pageSize, totalCount));
    }

    [HttpGet("memos/{id:int}")]
    [ProducesResponseType<CreditDebitMemoDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CreditDebitMemoDto>> GetMemo(int id, CancellationToken cancellationToken)
    {
        var memo = await GetMemoDto(id, cancellationToken);
        return memo is null ? NotFound() : Ok(memo);
    }

    [HttpPost("memos")]
    [ProducesResponseType<CreditDebitMemoDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<CreditDebitMemoDto>> CreateMemo(
        CreditDebitMemoRequest request,
        CancellationToken cancellationToken)
    {
        await ValidateMemoRequest(request, cancellationToken);
        if (!ModelState.IsValid) return ValidationProblem(ModelState);

        var memo = new TCrdbhd();
        ApplyMemoRequest(memo, request);
        InitializeLegacyStrings(memo);
        memo.FU1id = Clean(request.Operator);
        memo.FU1date = DateTime.Now;
        dbContext.TCrdbhds.Add(memo);
        await dbContext.SaveChangesAsync(cancellationToken);
        return CreatedAtAction(nameof(GetMemo), new { id = memo.FId }, await GetMemoDto(memo.FId, cancellationToken));
    }

    [HttpPut("memos/{id:int}")]
    [ProducesResponseType<CreditDebitMemoDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CreditDebitMemoDto>> UpdateMemo(
        int id,
        CreditDebitMemoRequest request,
        CancellationToken cancellationToken)
    {
        await ValidateMemoRequest(request, cancellationToken);
        if (!ModelState.IsValid) return ValidationProblem(ModelState);
        var memo = await dbContext.TCrdbhds.FindAsync([id], cancellationToken);
        if (memo is null) return NotFound();
        ApplyMemoRequest(memo, request);
        memo.FU2id = Clean(request.Operator);
        memo.FU2date = DateTime.Now;
        await dbContext.SaveChangesAsync(cancellationToken);
        return Ok(await GetMemoDto(id, cancellationToken));
    }

    [HttpDelete("memos/{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> DeleteMemo(int id, CancellationToken cancellationToken)
    {
        var memo = await dbContext.TCrdbhds.FindAsync([id], cancellationToken);
        if (memo is null) return NotFound();
        var lines = await dbContext.TCrdbdetails.CountAsync(item => item.FCrDbHdid == id, cancellationToken);
        var payments = await dbContext.TDepodetails.CountAsync(item => item.FTbname == HeaderTable && item.FTbid == id, cancellationToken);
        var journals = await dbContext.TSliphds.CountAsync(item => item.FTbname == HeaderTable && item.FTbid == id, cancellationToken);
        if (lines + payments + journals > 0)
        {
            return ConflictWithDependencies(
                "The credit/debit memo cannot be deleted while line, payment, or journal records exist.",
                new { lines, paymentAllocations = payments, journals });
        }

        dbContext.TCrdbhds.Remove(memo);
        await dbContext.SaveChangesAsync(cancellationToken);
        return NoContent();
    }

    [HttpGet("memos/{memoId:int}/lines")]
    [ProducesResponseType<PagedResponse<CreditDebitMemoLineDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PagedResponse<CreditDebitMemoLineDto>>> GetLines(
        int memoId,
        [FromQuery] string? search,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 25,
        CancellationToken cancellationToken = default)
    {
        if (!await dbContext.TCrdbhds.AnyAsync(item => item.FId == memoId, cancellationToken)) return NotFound();
        (page, pageSize) = NormalizePaging(page, pageSize);
        var query = dbContext.TCrdbdetails.AsNoTracking().Where(line => line.FCrDbHdid == memoId);
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(line => line.FCrdbcode.Contains(term) || line.FDescription.Contains(term));
        }

        var totalCount = await query.CountAsync(cancellationToken);
        var firstRow = ((page - 1) * pageSize) + 1;
        var lastRow = page * pageSize;
        var items = await ProjectLines(CreateLinePageQuery(memoId, search, firstRow, lastRow).OrderBy(line => line.FId))
            .ToListAsync(cancellationToken);
        return Ok(ToPagedResponse(items, page, pageSize, totalCount));
    }

    [HttpGet("lines/{id:int}")]
    [ProducesResponseType<CreditDebitMemoLineDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CreditDebitMemoLineDto>> GetLine(int id, CancellationToken cancellationToken)
    {
        var line = await GetLineDto(id, cancellationToken);
        return line is null ? NotFound() : Ok(line);
    }

    [HttpPost("memos/{memoId:int}/lines")]
    [ProducesResponseType<CreditDebitMemoLineDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CreditDebitMemoLineDto>> CreateLine(
        int memoId,
        CreditDebitMemoLineRequest request,
        CancellationToken cancellationToken)
    {
        ValidateLineRequest(request);
        if (!ModelState.IsValid) return ValidationProblem(ModelState);
        if (!await dbContext.TCrdbhds.AnyAsync(item => item.FId == memoId, cancellationToken))
            return NotFound(new ProblemDetails { Title = "Credit/debit memo not found." });
        var line = new TCrdbdetail { FCrDbHdid = memoId };
        ApplyLineRequest(line, request);
        InitializeLegacyStrings(line);
        dbContext.TCrdbdetails.Add(line);
        await dbContext.SaveChangesAsync(cancellationToken);
        return CreatedAtAction(nameof(GetLine), new { id = line.FId }, await GetLineDto(line.FId, cancellationToken));
    }

    [HttpPut("lines/{id:int}")]
    [ProducesResponseType<CreditDebitMemoLineDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CreditDebitMemoLineDto>> UpdateLine(
        int id,
        CreditDebitMemoLineRequest request,
        CancellationToken cancellationToken)
    {
        ValidateLineRequest(request);
        if (!ModelState.IsValid) return ValidationProblem(ModelState);
        var line = await dbContext.TCrdbdetails.FindAsync([id], cancellationToken);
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
        var line = await dbContext.TCrdbdetails.FindAsync([id], cancellationToken);
        if (line is null) return NotFound();
        var journalLines = await dbContext.TSlipdetails.CountAsync(
            item => item.FStbname == DetailTable && item.FStbid == id, cancellationToken);
        if (journalLines > 0)
            return ConflictWithDependencies("The memo line cannot be deleted while journal lines reference it.", new { journalLines });
        dbContext.TCrdbdetails.Remove(line);
        await dbContext.SaveChangesAsync(cancellationToken);
        return NoContent();
    }

    private IQueryable<CreditDebitMemoDto> ProjectMemos(IQueryable<TCrdbhd> query) =>
        query.Select(memo => new CreditDebitMemoDto(
            memo.FId, memo.FTbname, memo.FTbid, memo.FAgent,
            dbContext.TCompanies.Where(company => company.FId == memo.FAgent).Select(company => company.FSname).FirstOrDefault() ?? string.Empty,
            memo.FCrDbNo, memo.FInvoiceDate, memo.FPostDate, memo.FDueDate, memo.FTotal, memo.FPaidAmt, memo.FTotal - memo.FPaidAmt,
            dbContext.TCrdbdetails.Where(line => line.FCrDbHdid == memo.FId).Sum(line => (double?)line.FDebit) ?? 0,
            dbContext.TCrdbdetails.Where(line => line.FCrDbHdid == memo.FId).Sum(line => (double?)line.FCredit) ?? 0,
            memo.FCurrency, memo.FTerms, memo.FSettled == "Y", memo.FCheckNo, memo.FPaidDate, memo.FProfitShare,
            memo.FNotShow == "Y", memo.FYourRef, memo.FBranchdb,
            dbContext.TCrdbdetails.Count(line => line.FCrDbHdid == memo.FId),
            dbContext.TDepodetails.Count(item => item.FTbname == HeaderTable && item.FTbid == memo.FId),
            dbContext.TSliphds.Count(item => item.FTbname == HeaderTable && item.FTbid == memo.FId),
            memo.FU1id));

    private IQueryable<CreditDebitMemoLineDto> ProjectLines(IQueryable<TCrdbdetail> query) =>
        query.Select(line => new CreditDebitMemoLineDto(
            line.FId, line.FCrDbHdid, line.FStbname, line.FStbid, line.FCrdbcode, line.FDescription,
            line.FRevenue, line.FCost, line.FDebit, line.FCredit, line.FPpcc, line.FPshare == "Y", line.FPshareField,
            dbContext.TSlipdetails.Count(item => item.FStbname == DetailTable && item.FStbid == line.FId)));

    private Task<CreditDebitMemoDto?> GetMemoDto(int id, CancellationToken token) =>
        ProjectMemos(dbContext.TCrdbhds.AsNoTracking().Where(item => item.FId == id)).SingleOrDefaultAsync(token);

    private Task<CreditDebitMemoLineDto?> GetLineDto(int id, CancellationToken token) =>
        ProjectLines(dbContext.TCrdbdetails.AsNoTracking().Where(item => item.FId == id)).SingleOrDefaultAsync(token);

    private IQueryable<TCrdbdetail> CreateLinePageQuery(int memoId, string? search, int firstRow, int lastRow)
    {
        if (string.IsNullOrWhiteSpace(search))
            return dbContext.TCrdbdetails.FromSqlInterpolated($"""
                SELECT page.* FROM (
                    SELECT source.*, ROW_NUMBER() OVER (ORDER BY source.F_ID) AS __RowNumber
                    FROM T_CRDBDETAIL AS source WHERE source.F_CrDbHDID = {memoId}
                ) AS page WHERE page.__RowNumber BETWEEN {firstRow} AND {lastRow}
                """).AsNoTracking();
        var pattern = $"%{EscapeLikePattern(search.Trim())}%";
        return dbContext.TCrdbdetails.FromSqlInterpolated($"""
            SELECT page.* FROM (
                SELECT source.*, ROW_NUMBER() OVER (ORDER BY source.F_ID) AS __RowNumber
                FROM T_CRDBDETAIL AS source
                WHERE source.F_CrDbHDID = {memoId}
                  AND (source.F_CRDBCODE LIKE {pattern} OR source.F_Description LIKE {pattern})
            ) AS page WHERE page.__RowNumber BETWEEN {firstRow} AND {lastRow}
            """).AsNoTracking();
    }

    private async Task ValidateMemoRequest(CreditDebitMemoRequest request, CancellationToken token)
    {
        ValidateSmallDateTime(nameof(request.InvoiceDate), request.InvoiceDate);
        ValidateSmallDateTime(nameof(request.PostDate), request.PostDate);
        ValidateSmallDateTime(nameof(request.DueDate), request.DueDate);
        ValidateSmallDateTime(nameof(request.PaidDate), request.PaidDate);
        if (request.InvoiceDate.HasValue && request.DueDate.HasValue && request.DueDate < request.InvoiceDate)
            ModelState.AddModelError(nameof(request.DueDate), "Due date must be on or after the invoice date.");
        if (request.PaidAmount > Math.Abs(request.Total))
            ModelState.AddModelError(nameof(request.PaidAmount), "Paid amount cannot exceed the absolute memo total.");
        if (request.AgentCompanyId > 0 && !await dbContext.TCompanies.AnyAsync(item => item.FId == request.AgentCompanyId, token))
            ModelState.AddModelError(nameof(request.AgentCompanyId), "Agent company does not exist.");
    }

    private void ValidateLineRequest(CreditDebitMemoLineRequest request)
    {
        if (request.Debit != 0 && request.Credit != 0)
            ModelState.AddModelError(nameof(request.Credit), "A memo line cannot contain both debit and credit amounts.");
    }

    private static void ApplyMemoRequest(TCrdbhd memo, CreditDebitMemoRequest request)
    {
        memo.FTbname = Clean(request.SourceTable); memo.FTbid = request.SourceId; memo.FAgent = request.AgentCompanyId;
        memo.FCrDbNo = request.MemoNumber.Trim(); memo.FInvoiceDate = request.InvoiceDate; memo.FPostDate = request.PostDate;
        memo.FDueDate = request.DueDate; memo.FTotal = request.Total; memo.FPaidAmt = request.PaidAmount;
        memo.FCurrency = request.Currency.Trim().ToUpperInvariant(); memo.FTerms = request.Terms; memo.FSettled = request.IsSettled ? "Y" : string.Empty;
        memo.FCheckNo = Clean(request.CheckNumber); memo.FPaidDate = request.PaidDate; memo.FProfitShare = request.ProfitShare;
        memo.FNotShow = request.IsHidden ? "Y" : string.Empty; memo.FMultiNameId = request.MultiNameId; memo.FYourRef = Clean(request.CustomerReference);
        memo.FBranchdb = Clean(request.BranchDatabase); memo.FBranchcrdbid = request.BranchMemoId;
    }

    private static void ApplyLineRequest(TCrdbdetail line, CreditDebitMemoLineRequest request)
    {
        line.FStbname = Clean(request.SourceTable); line.FStbid = request.SourceId; line.FCrdbcode = request.Code.Trim();
        line.FDescription = Clean(request.Description); line.FRevenue = request.Revenue; line.FCost = request.Cost;
        line.FDebit = request.Debit; line.FCredit = request.Credit; line.FPpcc = Clean(request.PrepaidCollect).ToUpperInvariant();
        line.FPshare = request.IsProfitShare ? "Y" : string.Empty; line.FPshareField = Clean(request.ProfitShareField);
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
