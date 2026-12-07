using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PlusWebApi.Contracts.AirExport;
using PlusWebApi.Contracts.Common;
using PlusWebApi.Data;
using PlusWebApi.Models;

namespace PlusWebApi.Controllers;

[ApiController]
[Route("api/air-export")]
public sealed class AirExportController(PlusDbContext dbContext) : ControllerBase
{
    private const int MaximumPageSize = 100;
    private static readonly DateTime SmallDateTimeMinimum = new(1900, 1, 1);
    private static readonly DateTime SmallDateTimeMaximum = new(2079, 6, 6, 23, 59, 59);

    [HttpGet("masters")]
    [ProducesResponseType<PagedResponse<AirExportMasterDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResponse<AirExportMasterDto>>> GetMasters(
        [FromQuery] string? search,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 25,
        CancellationToken cancellationToken = default)
    {
        (page, pageSize) = NormalizePaging(page, pageSize);
        var query = dbContext.TAommains.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(master =>
                master.FMawbNo.Contains(term) ||
                master.FRefNo.Contains(term) ||
                master.FFltno.Contains(term) ||
                master.FLoadingPort.Contains(term));
        }

        var totalCount = await query.CountAsync(cancellationToken);
        var firstRow = ((page - 1) * pageSize) + 1;
        var lastRow = page * pageSize;
        var pageQuery = CreateMasterPageQuery(search, firstRow, lastRow);
        var items = await ProjectMasters(
                pageQuery.OrderByDescending(master => master.FPostDate).ThenByDescending(master => master.FId))
            .ToListAsync(cancellationToken);
        return Ok(ToPagedResponse(items, page, pageSize, totalCount));
    }

    [HttpGet("masters/{id:int}")]
    [ProducesResponseType<AirExportMasterDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<AirExportMasterDto>> GetMaster(int id, CancellationToken cancellationToken)
    {
        var master = await GetMasterDto(id, cancellationToken);
        return master is null ? NotFound() : Ok(master);
    }

    [HttpPost("masters")]
    [ProducesResponseType<AirExportMasterDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<AirExportMasterDto>> CreateMaster(
        AirExportMasterRequest request,
        CancellationToken cancellationToken)
    {
        ValidateMasterDates(request);
        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }

        var master = new TAommain();
        ApplyMasterRequest(master, request);
        InitializeLegacyStrings(master);
        master.FPostDate = DateTime.Now;
        master.FU1date = DateTime.Now;

        dbContext.TAommains.Add(master);
        await dbContext.SaveChangesAsync(cancellationToken);
        var result = await GetMasterDto(master.FId, cancellationToken);
        return CreatedAtAction(nameof(GetMaster), new { id = master.FId }, result);
    }

    [HttpPut("masters/{id:int}")]
    [ProducesResponseType<AirExportMasterDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<AirExportMasterDto>> UpdateMaster(
        int id,
        AirExportMasterRequest request,
        CancellationToken cancellationToken)
    {
        ValidateMasterDates(request);
        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }

        var master = await dbContext.TAommains.FindAsync([id], cancellationToken);
        if (master is null)
        {
            return NotFound();
        }

        ApplyMasterRequest(master, request);
        master.FU2date = DateTime.Now;
        await dbContext.SaveChangesAsync(cancellationToken);
        return Ok(await GetMasterDto(id, cancellationToken));
    }

    [HttpDelete("masters/{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> DeleteMaster(int id, CancellationToken cancellationToken)
    {
        var master = await dbContext.TAommains.FindAsync([id], cancellationToken);
        if (master is null)
        {
            return NotFound();
        }

        var houseCount = await dbContext.TAohmains.CountAsync(item => item.FAomblid == id, cancellationToken);
        var pickupCount = await CountPickupDependencies("T_AOMMAIN", id, cancellationToken);
        var otherInfoCount = await CountOtherInfoDependencies("T_AOMMAIN", id, cancellationToken);
        var aesCount = await CountAesDependencies("T_AOMMAIN", id, cancellationToken);
        var invoiceCount = await CountInvoiceDependencies("AOM", id, cancellationToken);
        if (houseCount + pickupCount + otherInfoCount + aesCount + invoiceCount > 0)
        {
            return ConflictWithDependencies(
                "The air export master cannot be deleted while dependent records exist.",
                new
                {
                    houses = houseCount,
                    pickups = pickupCount,
                    otherInfo = otherInfoCount,
                    aesFilings = aesCount,
                    invoiceLines = invoiceCount
                });
        }

        dbContext.TAommains.Remove(master);
        await dbContext.SaveChangesAsync(cancellationToken);
        return NoContent();
    }

    [HttpGet("masters/{masterId:int}/houses")]
    [ProducesResponseType<PagedResponse<AirExportHouseDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PagedResponse<AirExportHouseDto>>> GetHouses(
        int masterId,
        [FromQuery] string? search,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 25,
        CancellationToken cancellationToken = default)
    {
        if (!await dbContext.TAommains.AnyAsync(item => item.FId == masterId, cancellationToken))
        {
            return NotFound();
        }

        (page, pageSize) = NormalizePaging(page, pageSize);
        var query = dbContext.TAohmains.AsNoTracking().Where(house => house.FAomblid == masterId);
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(house =>
                house.FHawbno.Contains(term) ||
                house.FExpRefNo.Contains(term) ||
                house.FSname.Contains(term) ||
                house.FCname.Contains(term));
        }

        var totalCount = await query.CountAsync(cancellationToken);
        var firstRow = ((page - 1) * pageSize) + 1;
        var lastRow = page * pageSize;
        var pageQuery = CreateHousePageQuery(masterId, search, firstRow, lastRow);
        var items = await ProjectHouses(pageQuery.OrderByDescending(house => house.FId))
            .ToListAsync(cancellationToken);
        return Ok(ToPagedResponse(items, page, pageSize, totalCount));
    }

    [HttpGet("houses/{id:int}")]
    [ProducesResponseType<AirExportHouseDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<AirExportHouseDto>> GetHouse(int id, CancellationToken cancellationToken)
    {
        var house = await GetHouseDto(id, cancellationToken);
        return house is null ? NotFound() : Ok(house);
    }

    [HttpPost("masters/{masterId:int}/houses")]
    [ProducesResponseType<AirExportHouseDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<AirExportHouseDto>> CreateHouse(
        int masterId,
        AirExportHouseRequest request,
        CancellationToken cancellationToken)
    {
        ValidateHouseDates(request);
        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }

        if (!await dbContext.TAommains.AnyAsync(item => item.FId == masterId, cancellationToken))
        {
            return NotFound(new ProblemDetails { Title = "Air export master not found." });
        }

        var house = new TAohmain { FAomblid = masterId };
        ApplyHouseRequest(house, request);
        InitializeLegacyStrings(house);
        house.FU1date = DateTime.Now;

        dbContext.TAohmains.Add(house);
        await dbContext.SaveChangesAsync(cancellationToken);
        var result = await GetHouseDto(house.FId, cancellationToken);
        return CreatedAtAction(nameof(GetHouse), new { id = house.FId }, result);
    }

    [HttpPut("houses/{id:int}")]
    [ProducesResponseType<AirExportHouseDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<AirExportHouseDto>> UpdateHouse(
        int id,
        AirExportHouseRequest request,
        CancellationToken cancellationToken)
    {
        ValidateHouseDates(request);
        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }

        var house = await dbContext.TAohmains.FindAsync([id], cancellationToken);
        if (house is null)
        {
            return NotFound();
        }

        ApplyHouseRequest(house, request);
        house.FU2date = DateTime.Now;
        await dbContext.SaveChangesAsync(cancellationToken);
        return Ok(await GetHouseDto(id, cancellationToken));
    }

    [HttpDelete("houses/{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> DeleteHouse(int id, CancellationToken cancellationToken)
    {
        var house = await dbContext.TAohmains.FindAsync([id], cancellationToken);
        if (house is null)
        {
            return NotFound();
        }

        var chargeCount = await dbContext.TAohaccts.CountAsync(item => item.FAohblid == id, cancellationToken);
        var additionalChargeCount = await dbContext.TAohchgs.CountAsync(item => item.FAohblid == id, cancellationToken);
        var purchaseOrderCount = await dbContext.TAohponos.CountAsync(item => item.FAohblid == id, cancellationToken);
        var pickupCount = await CountPickupDependencies("T_AOHMAIN", id, cancellationToken);
        var otherInfoCount = await CountOtherInfoDependencies("T_AOHMAIN", id, cancellationToken);
        var aesCount = await CountAesDependencies("T_AOHMAIN", id, cancellationToken);
        var invoiceCount = await CountInvoiceDependencies("AOH", id, cancellationToken);
        if (chargeCount + additionalChargeCount + purchaseOrderCount + pickupCount + otherInfoCount + aesCount + invoiceCount > 0)
        {
            return ConflictWithDependencies(
                "The air export house cannot be deleted while dependent records exist.",
                new
                {
                    charges = chargeCount,
                    additionalCharges = additionalChargeCount,
                    purchaseOrders = purchaseOrderCount,
                    pickups = pickupCount,
                    otherInfo = otherInfoCount,
                    aesFilings = aesCount,
                    invoiceLines = invoiceCount
                });
        }

        dbContext.TAohmains.Remove(house);
        await dbContext.SaveChangesAsync(cancellationToken);
        return NoContent();
    }

    private IQueryable<AirExportMasterDto> ProjectMasters(IQueryable<TAommain> query) =>
        query.Select(master => new AirExportMasterDto(
            master.FId,
            master.FMawbNo,
            master.FRefNo,
            master.FBldate,
            master.FAgent,
            master.FEta,
            master.FEtd,
            master.FCutOff,
            master.FFltno,
            master.FLcode,
            master.FLoadingPort,
            master.FDcode,
            master.FDischarge,
            master.FCommodity,
            master.FCarrier,
            master.FPkgs,
            master.FGrossWeight,
            master.FChgWeight,
            master.FBranch,
            master.FOperator,
            master.FFileClosed == "Y",
            dbContext.TAohmains.Count(house => house.FAomblid == master.FId)));

    private IQueryable<AirExportHouseDto> ProjectHouses(IQueryable<TAohmain> query) =>
        query.Select(house => new AirExportHouseDto(
            house.FId,
            house.FAomblid,
            house.FHawbno,
            house.FBldate,
            house.FAgent,
            house.FCustomer,
            house.FShipper,
            house.FSname,
            house.FConsignee,
            house.FCname,
            house.FNotify,
            house.FNname,
            house.FExpRefNo,
            house.FCommodity,
            house.FPkgs,
            house.FPunit,
            house.FGrossWeight,
            house.FChgWeight,
            house.FHloadingport,
            house.FHdischarge,
            house.FOperator,
            house.FFileClosed == "Y",
            dbContext.TAohaccts.Count(charge => charge.FAohblid == house.FId),
            dbContext.TAohchgs.Count(charge => charge.FAohblid == house.FId),
            dbContext.TAohponos.Count(order => order.FAohblid == house.FId)));

    private Task<AirExportMasterDto?> GetMasterDto(int id, CancellationToken cancellationToken) =>
        ProjectMasters(dbContext.TAommains.AsNoTracking().Where(master => master.FId == id))
            .SingleOrDefaultAsync(cancellationToken);

    private Task<AirExportHouseDto?> GetHouseDto(int id, CancellationToken cancellationToken) =>
        ProjectHouses(dbContext.TAohmains.AsNoTracking().Where(house => house.FId == id))
            .SingleOrDefaultAsync(cancellationToken);

    private IQueryable<TAommain> CreateMasterPageQuery(string? search, int firstRow, int lastRow)
    {
        if (string.IsNullOrWhiteSpace(search))
        {
            return dbContext.TAommains.FromSqlInterpolated($"""
                SELECT page.* FROM (
                    SELECT source.*, ROW_NUMBER() OVER (ORDER BY source.F_PostDate DESC, source.F_ID DESC) AS __RowNumber
                    FROM T_AOMMAIN AS source
                ) AS page WHERE page.__RowNumber BETWEEN {firstRow} AND {lastRow}
                """).AsNoTracking();
        }

        var pattern = $"%{EscapeLikePattern(search.Trim())}%";
        return dbContext.TAommains.FromSqlInterpolated($"""
            SELECT page.* FROM (
                SELECT source.*, ROW_NUMBER() OVER (ORDER BY source.F_PostDate DESC, source.F_ID DESC) AS __RowNumber
                FROM T_AOMMAIN AS source
                WHERE source.F_MawbNo LIKE {pattern} OR source.F_RefNo LIKE {pattern}
                   OR source.F_FLTNo LIKE {pattern} OR source.F_LoadingPort LIKE {pattern}
            ) AS page WHERE page.__RowNumber BETWEEN {firstRow} AND {lastRow}
            """).AsNoTracking();
    }

    private IQueryable<TAohmain> CreateHousePageQuery(int masterId, string? search, int firstRow, int lastRow)
    {
        if (string.IsNullOrWhiteSpace(search))
        {
            return dbContext.TAohmains.FromSqlInterpolated($"""
                SELECT page.* FROM (
                    SELECT source.*, ROW_NUMBER() OVER (ORDER BY source.F_ID DESC) AS __RowNumber
                    FROM T_AOHMAIN AS source WHERE source.F_AOMBLID = {masterId}
                ) AS page WHERE page.__RowNumber BETWEEN {firstRow} AND {lastRow}
                """).AsNoTracking();
        }

        var pattern = $"%{EscapeLikePattern(search.Trim())}%";
        return dbContext.TAohmains.FromSqlInterpolated($"""
            SELECT page.* FROM (
                SELECT source.*, ROW_NUMBER() OVER (ORDER BY source.F_ID DESC) AS __RowNumber
                FROM T_AOHMAIN AS source
                WHERE source.F_AOMBLID = {masterId}
                  AND (source.F_HAWBNo LIKE {pattern} OR source.F_ExpRefNo LIKE {pattern}
                    OR source.F_SName LIKE {pattern} OR source.F_CName LIKE {pattern})
            ) AS page WHERE page.__RowNumber BETWEEN {firstRow} AND {lastRow}
            """).AsNoTracking();
    }

    private static void ApplyMasterRequest(TAommain master, AirExportMasterRequest request)
    {
        master.FMawbNo = Clean(request.MasterAirWaybillNumber);
        master.FRefNo = request.ReferenceNumber.Trim();
        master.FBldate = request.AirWaybillDate;
        master.FAgent = request.AgentId;
        master.FEta = request.Eta;
        master.FEtd = request.Etd;
        master.FCutOff = request.CutOffDate;
        master.FBltype = Clean(request.BillOfLadingType);
        master.FShipper = request.ShipperId;
        master.FFltno = Clean(request.FlightNumber);
        master.FLcode = Clean(request.LoadingPortCode);
        master.FLoadingPort = Clean(request.LoadingPort);
        master.FDcode = Clean(request.DischargePortCode);
        master.FDischarge = Clean(request.DischargePort);
        master.FCommodity = Clean(request.Commodity);
        master.FCarrier = request.CarrierId;
        master.FIssuingCarrier = request.IssuingCarrierId;
        master.FPkgs = request.Packages;
        master.FGrossWeight = request.GrossWeight;
        master.FChgWeight = request.ChargeableWeight;
        master.FBranch = Clean(request.Branch);
        master.FOperator = Clean(request.Operator);
        master.FFileClosed = request.IsClosed ? "Y" : string.Empty;
    }

    private static void ApplyHouseRequest(TAohmain house, AirExportHouseRequest request)
    {
        house.FHawbno = request.HouseAirWaybillNumber.Trim();
        house.FBldate = request.AirWaybillDate;
        house.FBltype = Clean(request.BillOfLadingType);
        house.FAgent = request.AgentId;
        house.FCustomer = request.CustomerId;
        house.FExpRefNo = Clean(request.ExportReferenceNumber);
        house.FShipper = request.ShipperId;
        house.FSname = Clean(request.ShipperName);
        house.FConsignee = request.ConsigneeId;
        house.FCname = Clean(request.ConsigneeName);
        house.FNotify = request.NotifyPartyId;
        house.FNname = Clean(request.NotifyPartyName);
        house.FCommodity = Clean(request.Commodity);
        house.FPkgs = request.Packages;
        house.FPunit = Clean(request.PackageUnit);
        house.FGrossWeight = request.GrossWeight;
        house.FChgWeight = request.ChargeableWeight;
        house.FHloadingport = Clean(request.LoadingPort);
        house.FHdischarge = Clean(request.DischargePort);
        house.FOperator = Clean(request.Operator);
        house.FFileClosed = request.IsClosed ? "Y" : string.Empty;
    }

    private void ValidateMasterDates(AirExportMasterRequest request)
    {
        ValidateSmallDateTime(nameof(request.AirWaybillDate), request.AirWaybillDate);
        ValidateSmallDateTime(nameof(request.Eta), request.Eta);
        ValidateSmallDateTime(nameof(request.Etd), request.Etd);
        ValidateSmallDateTime(nameof(request.CutOffDate), request.CutOffDate);
        if (request.Eta.HasValue && request.Etd.HasValue && request.Eta < request.Etd)
        {
            ModelState.AddModelError(nameof(request.Eta), "ETA must be on or after ETD.");
        }
    }

    private void ValidateHouseDates(AirExportHouseRequest request) =>
        ValidateSmallDateTime(nameof(request.AirWaybillDate), request.AirWaybillDate);

    private void ValidateSmallDateTime(string field, DateTime? value)
    {
        if (value.HasValue && (value < SmallDateTimeMinimum || value > SmallDateTimeMaximum))
        {
            ModelState.AddModelError(field, "Date must be within the SQL smalldatetime range (1900-01-01 through 2079-06-06).");
        }
    }

    private Task<int> CountPickupDependencies(string tableName, int id, CancellationToken cancellationToken) =>
        dbContext.TPickupinfos.CountAsync(item => item.FTbname == tableName && item.FTbid == id, cancellationToken);

    private Task<int> CountOtherInfoDependencies(string tableName, int id, CancellationToken cancellationToken) =>
        dbContext.TAotherinfos.CountAsync(item => item.FTbname == tableName && item.FTbid == id, cancellationToken);

    private Task<int> CountAesDependencies(string tableName, int id, CancellationToken cancellationToken) =>
        dbContext.TAesmains.CountAsync(item => item.FTbname == tableName && item.FTbid == id, cancellationToken);

    private Task<int> CountInvoiceDependencies(string tableName, int id, CancellationToken cancellationToken) =>
        dbContext.TAoinvs.CountAsync(item => item.FTbname == tableName && item.FTbid == id, cancellationToken);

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
