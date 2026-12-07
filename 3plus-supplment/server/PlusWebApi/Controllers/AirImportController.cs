using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PlusWebApi.Contracts.AirImport;
using PlusWebApi.Contracts.Common;
using PlusWebApi.Data;
using PlusWebApi.Models;

namespace PlusWebApi.Controllers;

[ApiController]
[Route("api/air-import")]
public sealed class AirImportController(PlusDbContext dbContext) : ControllerBase
{
    private const int MaximumPageSize = 100;
    private static readonly DateTime SmallDateTimeMinimum = new(1900, 1, 1);
    private static readonly DateTime SmallDateTimeMaximum = new(2079, 6, 6, 23, 59, 59);

    [HttpGet("shipment-by-reference")]
    public async Task<IActionResult> GetShipmentByReference([FromQuery] string? reference, CancellationToken token)
    {
        if (string.IsNullOrWhiteSpace(reference) || reference.Trim().Length > 40)
            return BadRequest(new ProblemDetails { Title = "Enter a valid air import reference." });
        var input = reference.Trim();
        var matches = await dbContext.TAimmains.AsNoTracking()
            .Where(master => master.FRefNo == input)
            .Select(master => new { id = master.FId, masterAirWaybillNumber = master.FMawbNo })
            .Take(2).ToListAsync(token);
        if (matches.Count == 0) return NotFound();
        if (matches.Count > 1) return Conflict(new ProblemDetails { Title = "More than one air shipment uses this reference." });

        var master = matches[0];
        var houses = await dbContext.TAihmains.AsNoTracking().Where(house => house.FAimblid == master.id)
            .OrderBy(house => house.FId)
            .Select(house => new { id = house.FId, houseAirWaybillNumber = house.FHawbNo })
            .ToListAsync(token);
        return Ok(new { master, houses });
    }

    [HttpGet("masters")]
    [ProducesResponseType<PagedResponse<AirImportMasterDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResponse<AirImportMasterDto>>> GetMasters(
        [FromQuery] string? search,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 25,
        CancellationToken cancellationToken = default)
    {
        (page, pageSize) = NormalizePaging(page, pageSize);
        var query = dbContext.TAimmains.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(master =>
                master.FMawbNo.Contains(term) ||
                master.FRefNo.Contains(term) ||
                master.FAgentRefNo.Contains(term) ||
                master.FFltno.Contains(term));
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
    [ProducesResponseType<AirImportMasterDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<AirImportMasterDto>> GetMaster(int id, CancellationToken cancellationToken)
    {
        var master = await GetMasterDto(id, cancellationToken);
        return master is null ? NotFound() : Ok(master);
    }

    [HttpPost("masters")]
    [ProducesResponseType<AirImportMasterDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<AirImportMasterDto>> CreateMaster(
        AirImportMasterRequest request,
        CancellationToken cancellationToken)
    {
        ValidateMasterDates(request);
        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }

        var master = new TAimmain();
        ApplyMasterRequest(master, request);
        InitializeLegacyStrings(master);
        master.FPostDate = DateTime.Now;
        master.FU1date = DateTime.Now;

        dbContext.TAimmains.Add(master);
        await dbContext.SaveChangesAsync(cancellationToken);
        var result = await GetMasterDto(master.FId, cancellationToken);
        return CreatedAtAction(nameof(GetMaster), new { id = master.FId }, result);
    }

    [HttpPut("masters/{id:int}")]
    [ProducesResponseType<AirImportMasterDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<AirImportMasterDto>> UpdateMaster(
        int id,
        AirImportMasterRequest request,
        CancellationToken cancellationToken)
    {
        ValidateMasterDates(request);
        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }

        var master = await dbContext.TAimmains.FindAsync([id], cancellationToken);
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
        var master = await dbContext.TAimmains.FindAsync([id], cancellationToken);
        if (master is null)
        {
            return NotFound();
        }

        var houseCount = await dbContext.TAihmains.CountAsync(item => item.FAimblid == id, cancellationToken);
        var chargeCount = await dbContext.TAimaccts.CountAsync(item => item.FAimblid == id, cancellationToken);
        var pickupCount = await CountPickupDependencies("T_AIMMAIN", id, cancellationToken);
        var otherInfoCount = await CountOtherInfoDependencies("T_AIMMAIN", id, cancellationToken);
        if (houseCount + chargeCount + pickupCount + otherInfoCount > 0)
        {
            return ConflictWithDependencies(
                "The air import master cannot be deleted while dependent records exist.",
                new { houses = houseCount, charges = chargeCount, pickups = pickupCount, otherInfo = otherInfoCount });
        }

        dbContext.TAimmains.Remove(master);
        await dbContext.SaveChangesAsync(cancellationToken);
        return NoContent();
    }

    [HttpGet("masters/{masterId:int}/houses")]
    [ProducesResponseType<PagedResponse<AirImportHouseDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PagedResponse<AirImportHouseDto>>> GetHouses(
        int masterId,
        [FromQuery] string? search,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 25,
        CancellationToken cancellationToken = default)
    {
        if (!await dbContext.TAimmains.AnyAsync(item => item.FId == masterId, cancellationToken))
        {
            return NotFound();
        }

        (page, pageSize) = NormalizePaging(page, pageSize);
        var query = dbContext.TAihmains.AsNoTracking().Where(house => house.FAimblid == masterId);
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(house =>
                house.FHawbNo.Contains(term) ||
                house.FCustRefNo.Contains(term) ||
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
    [ProducesResponseType<AirImportHouseDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<AirImportHouseDto>> GetHouse(int id, CancellationToken cancellationToken)
    {
        var house = await GetHouseDto(id, cancellationToken);
        return house is null ? NotFound() : Ok(house);
    }

    [HttpPost("masters/{masterId:int}/houses")]
    [ProducesResponseType<AirImportHouseDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<AirImportHouseDto>> CreateHouse(
        int masterId,
        AirImportHouseRequest request,
        CancellationToken cancellationToken)
    {
        ValidateHouseDates(request);
        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }

        if (!await dbContext.TAimmains.AnyAsync(item => item.FId == masterId, cancellationToken))
        {
            return NotFound(new ProblemDetails { Title = "Air import master not found." });
        }

        var house = new TAihmain { FAimblid = masterId };
        ApplyHouseRequest(house, request);
        InitializeLegacyStrings(house);
        house.FU1date = DateTime.Now;

        dbContext.TAihmains.Add(house);
        await dbContext.SaveChangesAsync(cancellationToken);
        var result = await GetHouseDto(house.FId, cancellationToken);
        return CreatedAtAction(nameof(GetHouse), new { id = house.FId }, result);
    }

    [HttpPut("houses/{id:int}")]
    [ProducesResponseType<AirImportHouseDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<AirImportHouseDto>> UpdateHouse(
        int id,
        AirImportHouseRequest request,
        CancellationToken cancellationToken)
    {
        ValidateHouseDates(request);
        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }

        var house = await dbContext.TAihmains.FindAsync([id], cancellationToken);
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
        var house = await dbContext.TAihmains.FindAsync([id], cancellationToken);
        if (house is null)
        {
            return NotFound();
        }

        var chargeCount = await dbContext.TAihaccts.CountAsync(item => item.FAihblid == id, cancellationToken);
        var purchaseOrderCount = await dbContext.TAihponos.CountAsync(item => item.FAihblid == id, cancellationToken);
        var pickupCount = await CountPickupDependencies("T_AIHMAIN", id, cancellationToken);
        var otherInfoCount = await CountOtherInfoDependencies("T_AIHMAIN", id, cancellationToken);
        if (chargeCount + purchaseOrderCount + pickupCount + otherInfoCount > 0)
        {
            return ConflictWithDependencies(
                "The air import house cannot be deleted while dependent records exist.",
                new
                {
                    charges = chargeCount,
                    purchaseOrders = purchaseOrderCount,
                    pickups = pickupCount,
                    otherInfo = otherInfoCount
                });
        }

        dbContext.TAihmains.Remove(house);
        await dbContext.SaveChangesAsync(cancellationToken);
        return NoContent();
    }

    private IQueryable<AirImportMasterDto> ProjectMasters(IQueryable<TAimmain> query) =>
        query.Select(master => new AirImportMasterDto(
            master.FId,
            master.FRefNo,
            master.FMawbNo,
            master.FManifestNo,
            master.FCarrier,
            master.FAgent,
            master.FAgentRefNo,
            master.FFltno,
            master.FEta,
            master.FEtd,
            master.FLcode,
            master.FLoadingPort,
            master.FDcode,
            master.FDischarge,
            master.FPkgs,
            master.FGrossWeight,
            master.FChgWeight,
            master.FCurrency,
            master.FBranch,
            master.FOperator,
            master.FFileClosed == "Y",
            dbContext.TAihmains.Count(house => house.FAimblid == master.FId),
            dbContext.TAimaccts.Count(charge => charge.FAimblid == master.FId)));

    private IQueryable<AirImportHouseDto> ProjectHouses(IQueryable<TAihmain> query) =>
        query.Select(house => new AirImportHouseDto(
            house.FId,
            house.FAimblid,
            house.FHawbNo,
            house.FAgent,
            house.FCustomer,
            house.FShipper,
            house.FSname,
            house.FConsignee,
            house.FCname,
            house.FNotify,
            house.FNname,
            house.FCommodity,
            house.FPkgs,
            house.FPunit,
            house.FGrossWeight,
            house.FChgWeight,
            house.FFinalDest,
            house.FFeta,
            house.FPickupDate,
            house.FOperator,
            house.FFileClosed == "Y",
            dbContext.TAihaccts.Count(charge => charge.FAihblid == house.FId),
            dbContext.TAihponos.Count(order => order.FAihblid == house.FId)));

    private Task<AirImportMasterDto?> GetMasterDto(int id, CancellationToken cancellationToken) =>
        ProjectMasters(dbContext.TAimmains.AsNoTracking().Where(master => master.FId == id))
            .SingleOrDefaultAsync(cancellationToken);

    private Task<AirImportHouseDto?> GetHouseDto(int id, CancellationToken cancellationToken) =>
        ProjectHouses(dbContext.TAihmains.AsNoTracking().Where(house => house.FId == id))
            .SingleOrDefaultAsync(cancellationToken);

    private IQueryable<TAimmain> CreateMasterPageQuery(string? search, int firstRow, int lastRow)
    {
        if (string.IsNullOrWhiteSpace(search))
        {
            return dbContext.TAimmains.FromSqlInterpolated($"""
                SELECT page.* FROM (
                    SELECT source.*, ROW_NUMBER() OVER (ORDER BY source.F_PostDate DESC, source.F_ID DESC) AS __RowNumber
                    FROM T_AIMMAIN AS source
                ) AS page WHERE page.__RowNumber BETWEEN {firstRow} AND {lastRow}
                """).AsNoTracking();
        }

        var pattern = $"%{EscapeLikePattern(search.Trim())}%";
        return dbContext.TAimmains.FromSqlInterpolated($"""
            SELECT page.* FROM (
                SELECT source.*, ROW_NUMBER() OVER (ORDER BY source.F_PostDate DESC, source.F_ID DESC) AS __RowNumber
                FROM T_AIMMAIN AS source
                WHERE source.F_MawbNo LIKE {pattern} OR source.F_RefNo LIKE {pattern}
                   OR source.F_AgentRefNo LIKE {pattern} OR source.F_FLTno LIKE {pattern}
            ) AS page WHERE page.__RowNumber BETWEEN {firstRow} AND {lastRow}
            """).AsNoTracking();
    }

    private IQueryable<TAihmain> CreateHousePageQuery(int masterId, string? search, int firstRow, int lastRow)
    {
        if (string.IsNullOrWhiteSpace(search))
        {
            return dbContext.TAihmains.FromSqlInterpolated($"""
                SELECT page.* FROM (
                    SELECT source.*, ROW_NUMBER() OVER (ORDER BY source.F_ID DESC) AS __RowNumber
                    FROM T_AIHMAIN AS source WHERE source.F_AIMBLID = {masterId}
                ) AS page WHERE page.__RowNumber BETWEEN {firstRow} AND {lastRow}
                """).AsNoTracking();
        }

        var pattern = $"%{EscapeLikePattern(search.Trim())}%";
        return dbContext.TAihmains.FromSqlInterpolated($"""
            SELECT page.* FROM (
                SELECT source.*, ROW_NUMBER() OVER (ORDER BY source.F_ID DESC) AS __RowNumber
                FROM T_AIHMAIN AS source
                WHERE source.F_AIMBLID = {masterId}
                  AND (source.F_HawbNo LIKE {pattern} OR source.F_CustRefNo LIKE {pattern}
                    OR source.F_SName LIKE {pattern} OR source.F_CName LIKE {pattern})
            ) AS page WHERE page.__RowNumber BETWEEN {firstRow} AND {lastRow}
            """).AsNoTracking();
    }

    private static void ApplyMasterRequest(TAimmain master, AirImportMasterRequest request)
    {
        master.FRefNo = request.ReferenceNumber.Trim();
        master.FMawbNo = Clean(request.MasterAirWaybillNumber);
        master.FSmawbNo = Clean(request.SubMasterAirWaybillNumber);
        master.FManifestNo = Clean(request.ManifestNumber);
        master.FCarrier = request.CarrierId;
        master.FAgent = request.AgentId;
        master.FAgentRefNo = Clean(request.AgentReferenceNumber);
        master.FFltno = Clean(request.FlightNumber);
        master.FEta = request.Eta;
        master.FEtd = request.Etd;
        master.FLcode = Clean(request.LoadingPortCode);
        master.FLoadingPort = Clean(request.LoadingPort);
        master.FDcode = Clean(request.DischargePortCode);
        master.FDischarge = Clean(request.DischargePort);
        master.FPkgs = request.Packages;
        master.FGrossWeight = request.GrossWeight;
        master.FChgWeight = request.ChargeableWeight;
        master.FCurrency = Clean(request.Currency);
        master.FBranch = Clean(request.Branch);
        master.FOperator = Clean(request.Operator);
        master.FFileClosed = request.IsClosed ? "Y" : string.Empty;
    }

    private static void ApplyHouseRequest(TAihmain house, AirImportHouseRequest request)
    {
        house.FHawbNo = request.HouseAirWaybillNumber.Trim();
        house.FAgent = request.AgentId;
        house.FAgentRefNo = Clean(request.AgentReferenceNumber);
        house.FCustomer = request.CustomerId;
        house.FCustRefNo = Clean(request.CustomerReferenceNumber);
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
        house.FFcode = Clean(request.FinalDestinationCode);
        house.FFinalDest = Clean(request.FinalDestination);
        house.FFeta = request.FinalEta;
        house.FPickupDate = request.PickupDate;
        house.FOperator = Clean(request.Operator);
        house.FFileClosed = request.IsClosed ? "Y" : string.Empty;
    }

    private void ValidateMasterDates(AirImportMasterRequest request)
    {
        ValidateSmallDateTime(nameof(request.Eta), request.Eta);
        ValidateSmallDateTime(nameof(request.Etd), request.Etd);
        if (request.Eta.HasValue && request.Etd.HasValue && request.Eta < request.Etd)
        {
            ModelState.AddModelError(nameof(request.Eta), "ETA must be on or after ETD.");
        }
    }

    private void ValidateHouseDates(AirImportHouseRequest request)
    {
        ValidateSmallDateTime(nameof(request.FinalEta), request.FinalEta);
        ValidateSmallDateTime(nameof(request.PickupDate), request.PickupDate);
    }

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
