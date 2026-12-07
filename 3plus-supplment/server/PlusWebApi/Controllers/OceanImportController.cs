using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PlusWebApi.Contracts.Common;
using PlusWebApi.Contracts.OceanImport;
using PlusWebApi.Data;
using PlusWebApi.Models;

namespace PlusWebApi.Controllers;

[ApiController]
[Route("api/ocean-import")]
public sealed class OceanImportController(PlusDbContext dbContext) : ControllerBase
{
    private const int MaximumPageSize = 100;
    private static readonly DateTime SmallDateTimeMinimum = new(1900, 1, 1);
    private static readonly DateTime SmallDateTimeMaximum = new(2079, 6, 6, 23, 59, 59);

    [HttpGet("resolve-shipment")]
    public async Task<IActionResult> ResolveShipment([FromQuery] string? search, CancellationToken token)
    {
        var term = search?.Trim();
        if (string.IsNullOrEmpty(term) || term.Length > 100)
            return BadRequest(new { message = "Enter a PLUS reference, HBL, or MBL of 100 characters or fewer." });

        var masters = dbContext.TOimmains.AsNoTracking().Where(master => master.FRefNo != "");
        var references = await masters.Where(master => master.FRefNo == term)
            .Select(master => new { reference = master.FRefNo, masterId = master.FId })
            .Take(2).ToListAsync(token);
        if (references.Count > 1)
            return Conflict(new { message = "More than one shipment has this PLUS reference." });
        if (references.Count == 1)
            return await ResolveWithContainers(references[0].reference, references[0].masterId, "reference", null, null, token);

        var houseBills = from house in dbContext.TOihmains.AsNoTracking()
                         join master in masters on house.FOimblid equals master.FId
                         where house.FHblno == term
                         select new { reference = master.FRefNo, masterId = master.FId, billId = house.FId, bill = house.FHblno, kind = "house" };
        var masterBills = masters.Where(master => master.FMblno == term)
            .Select(master => new { reference = master.FRefNo, masterId = master.FId, billId = master.FId, bill = master.FMblno, kind = "master" });
        var houses = await houseBills.Take(2).ToListAsync(token);
        var masterMatches = await masterBills.Take(2).ToListAsync(token);
        if (houses.Count + masterMatches.Count > 1)
            return Conflict(new { message = "This B/L matches more than one record. Search by the PLUS reference instead." });
        if (houses.Count + masterMatches.Count == 0)
            return NotFound(new { message = "No shipment matched the reference, HBL, or MBL." });
        var result = houses.Count == 1 ? houses[0] : masterMatches[0];
        return await ResolveWithContainers(result.reference, result.masterId, result.kind, result.billId, result.bill, token);
    }

    private async Task<IActionResult> ResolveWithContainers(
        string reference, int masterId, string kind, int? billId, string? bill, CancellationToken token)
    {
        var containers = dbContext.TOimcontainers.AsNoTracking()
            .Where(container => container.FOimblid == masterId && container.FContainerNo.Trim() != "");
        var master = await containers.Select(container => container.FContainerNo.Trim().ToUpper()).Distinct().CountAsync(token);
        var houseContainers = from house in dbContext.TOihmains.AsNoTracking()
                              join link in dbContext.TOihcontainers.AsNoTracking() on house.FId equals link.FOihblid
                              join container in containers on link.FOimcntId equals container.FId
                              where house.FOimblid == masterId
                              select new { id = house.FId, number = container.FContainerNo.Trim().ToUpper() };
        var houses = await houseContainers.Distinct().GroupBy(container => container.id)
            .Select(group => new { id = group.Key, count = group.Count() }).ToListAsync(token);
        return Ok(new { reference, masterId, kind, billId, bill, containerCounts = new { master, houses } });
    }

    [HttpGet("masters")]
    [ProducesResponseType<PagedResponse<OceanImportMasterDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResponse<OceanImportMasterDto>>> GetMasters(
        [FromQuery] string? search,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 25,
        CancellationToken cancellationToken = default)
    {
        (page, pageSize) = NormalizePaging(page, pageSize);
        var query = dbContext.TOimmains.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(master =>
                master.FMblno.Contains(term) ||
                master.FRefNo.Contains(term) ||
                master.FAgentRefNo.Contains(term) ||
                master.FVessel.Contains(term));
        }

        var totalCount = await query.CountAsync(cancellationToken);
        var firstRow = ((page - 1) * pageSize) + 1;
        var lastRow = page * pageSize;
        var pageQuery = CreateMasterPageQuery(search, firstRow, lastRow);
        var items = await pageQuery
            .OrderByDescending(master => master.FPostDate)
            .ThenByDescending(master => master.FId)
            .Select(master => new OceanImportMasterDto(
                master.FId,
                master.FMblno,
                master.FRefNo,
                master.FAgentRefNo,
                master.FMCommodity,
                master.FAgent,
                master.FEta,
                master.FEtd,
                master.FVessel,
                master.FVoyage,
                master.FCarrier,
                master.FLoadingPort,
                master.FDisCharge,
                master.FFinalDest,
                master.FMoveType,
                master.FLclfcl,
                master.FBranch,
                master.FOperator,
                master.FFileClosed == "Y",
                dbContext.TOihmains.Count(house => house.FOimblid == master.FId),
                dbContext.TOimcontainers.Count(container => container.FOimblid == master.FId),
                dbContext.TOimaccts.Count(charge => charge.FOimblid == master.FId)))
            .ToListAsync(cancellationToken);

        return Ok(ToPagedResponse(items, page, pageSize, totalCount));
    }

    [HttpGet("masters/{id:int}")]
    [ProducesResponseType<OceanImportMasterDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<OceanImportMasterDto>> GetMaster(
        int id,
        CancellationToken cancellationToken)
    {
        var master = await dbContext.TOimmains
            .AsNoTracking()
            .Where(item => item.FId == id)
            .Select(item => new OceanImportMasterDto(
                item.FId,
                item.FMblno,
                item.FRefNo,
                item.FAgentRefNo,
                item.FMCommodity,
                item.FAgent,
                item.FEta,
                item.FEtd,
                item.FVessel,
                item.FVoyage,
                item.FCarrier,
                item.FLoadingPort,
                item.FDisCharge,
                item.FFinalDest,
                item.FMoveType,
                item.FLclfcl,
                item.FBranch,
                item.FOperator,
                item.FFileClosed == "Y",
                dbContext.TOihmains.Count(house => house.FOimblid == item.FId),
                dbContext.TOimcontainers.Count(container => container.FOimblid == item.FId),
                dbContext.TOimaccts.Count(charge => charge.FOimblid == item.FId)))
            .SingleOrDefaultAsync(cancellationToken);

        return master is null ? NotFound() : Ok(master);
    }

    [HttpPost("masters")]
    [ProducesResponseType<OceanImportMasterDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<OceanImportMasterDto>> CreateMaster(
        OceanImportMasterRequest request,
        CancellationToken cancellationToken)
    {
        ValidateMasterDates(request);
        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }

        var master = new TOimmain();
        ApplyMasterRequest(master, request);
        InitializeLegacyStrings(master);
        master.FPostDate = DateTime.Now;
        master.FU1date = DateTime.Now;

        dbContext.TOimmains.Add(master);
        await dbContext.SaveChangesAsync(cancellationToken);

        var result = await GetMasterDto(master.FId, cancellationToken);
        return CreatedAtAction(nameof(GetMaster), new { id = master.FId }, result);
    }

    [HttpPut("masters/{id:int}")]
    [ProducesResponseType<OceanImportMasterDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<OceanImportMasterDto>> UpdateMaster(
        int id,
        OceanImportMasterRequest request,
        CancellationToken cancellationToken)
    {
        ValidateMasterDates(request);
        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }

        var master = await dbContext.TOimmains.FindAsync([id], cancellationToken);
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
        var master = await dbContext.TOimmains.FindAsync([id], cancellationToken);
        if (master is null)
        {
            return NotFound();
        }

        var houseCount = await dbContext.TOihmains.CountAsync(item => item.FOimblid == id, cancellationToken);
        var containerCount = await dbContext.TOimcontainers.CountAsync(item => item.FOimblid == id, cancellationToken);
        var chargeCount = await dbContext.TOimaccts.CountAsync(item => item.FOimblid == id, cancellationToken);
        var pickupCount = await dbContext.TPickupinfos.CountAsync(
            item => item.FTbname == "T_OIMMAIN" && item.FTbid == id,
            cancellationToken);
        if (houseCount + containerCount + chargeCount + pickupCount > 0)
        {
            return ConflictWithDependencies(
                "The ocean import master cannot be deleted while dependent records exist.",
                new { houses = houseCount, containers = containerCount, charges = chargeCount, pickups = pickupCount });
        }

        dbContext.TOimmains.Remove(master);
        await dbContext.SaveChangesAsync(cancellationToken);
        return NoContent();
    }

    [HttpGet("masters/{masterId:int}/houses")]
    [ProducesResponseType<PagedResponse<OceanImportHouseDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PagedResponse<OceanImportHouseDto>>> GetHouses(
        int masterId,
        [FromQuery] string? search,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 25,
        CancellationToken cancellationToken = default)
    {
        if (!await dbContext.TOimmains.AnyAsync(item => item.FId == masterId, cancellationToken))
        {
            return NotFound();
        }

        (page, pageSize) = NormalizePaging(page, pageSize);
        var query = dbContext.TOihmains.AsNoTracking().Where(house => house.FOimblid == masterId);
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(house =>
                house.FHblno.Contains(term) ||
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
    [ProducesResponseType<OceanImportHouseDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<OceanImportHouseDto>> GetHouse(
        int id,
        CancellationToken cancellationToken)
    {
        var house = await GetHouseDto(id, cancellationToken);
        return house is null ? NotFound() : Ok(house);
    }

    [HttpPost("masters/{masterId:int}/houses")]
    [ProducesResponseType<OceanImportHouseDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<OceanImportHouseDto>> CreateHouse(
        int masterId,
        OceanImportHouseRequest request,
        CancellationToken cancellationToken)
    {
        ValidateHouseDates(request);
        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }

        if (!await dbContext.TOimmains.AnyAsync(item => item.FId == masterId, cancellationToken))
        {
            return NotFound(new ProblemDetails { Title = "Ocean import master not found." });
        }

        var house = new TOihmain { FOimblid = masterId };
        ApplyHouseRequest(house, request);
        InitializeLegacyStrings(house);
        house.FU1date = DateTime.Now;

        dbContext.TOihmains.Add(house);
        await dbContext.SaveChangesAsync(cancellationToken);

        var result = await GetHouseDto(house.FId, cancellationToken);
        return CreatedAtAction(nameof(GetHouse), new { id = house.FId }, result);
    }

    [HttpPut("houses/{id:int}")]
    [ProducesResponseType<OceanImportHouseDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<OceanImportHouseDto>> UpdateHouse(
        int id,
        OceanImportHouseRequest request,
        CancellationToken cancellationToken)
    {
        ValidateHouseDates(request);
        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }

        var house = await dbContext.TOihmains.FindAsync([id], cancellationToken);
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
        var house = await dbContext.TOihmains.FindAsync([id], cancellationToken);
        if (house is null)
        {
            return NotFound();
        }

        var containerCount = await dbContext.TOihcontainers.CountAsync(item => item.FOihblid == id, cancellationToken);
        var chargeCount = await dbContext.TOihaccts.CountAsync(item => item.FOihblid == id, cancellationToken);
        var purchaseOrderCount = await dbContext.TOihponos.CountAsync(item => item.FOihblid == id, cancellationToken);
        var pickupCount = await dbContext.TPickupinfos.CountAsync(
            item => item.FTbname == "T_OIHMAIN" && item.FTbid == id,
            cancellationToken);
        if (containerCount + chargeCount + purchaseOrderCount + pickupCount > 0)
        {
            return ConflictWithDependencies(
                "The ocean import house cannot be deleted while dependent records exist.",
                new
                {
                    containers = containerCount,
                    charges = chargeCount,
                    purchaseOrders = purchaseOrderCount,
                    pickups = pickupCount
                });
        }

        dbContext.TOihmains.Remove(house);
        await dbContext.SaveChangesAsync(cancellationToken);
        return NoContent();
    }

    private IQueryable<OceanImportHouseDto> ProjectHouses(IQueryable<TOihmain> query) =>
        query.Select(house => new OceanImportHouseDto(
            house.FId,
            house.FOimblid,
            house.FHblno,
            house.FCustomer,
            house.FShipper,
            house.FSname,
            house.FConsignee,
            house.FCname,
            house.FNotify,
            house.FNname,
            house.FCommodity,
            house.FCustRefNo,
            house.FPkgs,
            house.FPunit,
            house.FCbm,
            house.FKgs,
            house.FLbs,
            house.FFinalDest,
            house.FFeta,
            house.FPickupDate,
            house.FMoveType,
            house.FOperator,
            house.FFileClosed == "Y",
            dbContext.TOihcontainers.Count(container => container.FOihblid == house.FId),
            dbContext.TOihaccts.Count(charge => charge.FOihblid == house.FId),
            dbContext.TOihponos.Count(order => order.FOihblid == house.FId)));

    private Task<OceanImportMasterDto?> GetMasterDto(int id, CancellationToken cancellationToken) =>
        dbContext.TOimmains
            .AsNoTracking()
            .Where(master => master.FId == id)
            .Select(master => new OceanImportMasterDto(
                master.FId,
                master.FMblno,
                master.FRefNo,
                master.FAgentRefNo,
                master.FMCommodity,
                master.FAgent,
                master.FEta,
                master.FEtd,
                master.FVessel,
                master.FVoyage,
                master.FCarrier,
                master.FLoadingPort,
                master.FDisCharge,
                master.FFinalDest,
                master.FMoveType,
                master.FLclfcl,
                master.FBranch,
                master.FOperator,
                master.FFileClosed == "Y",
                dbContext.TOihmains.Count(house => house.FOimblid == master.FId),
                dbContext.TOimcontainers.Count(container => container.FOimblid == master.FId),
                dbContext.TOimaccts.Count(charge => charge.FOimblid == master.FId)))
            .SingleOrDefaultAsync(cancellationToken);

    private Task<OceanImportHouseDto?> GetHouseDto(int id, CancellationToken cancellationToken) =>
        ProjectHouses(dbContext.TOihmains.AsNoTracking().Where(house => house.FId == id))
            .SingleOrDefaultAsync(cancellationToken);

    private IQueryable<TOimmain> CreateMasterPageQuery(string? search, int firstRow, int lastRow)
    {
        if (string.IsNullOrWhiteSpace(search))
        {
            return dbContext.TOimmains.FromSqlInterpolated($"""
                SELECT page.*
                FROM (
                    SELECT source.*, ROW_NUMBER() OVER (ORDER BY source.F_PostDate DESC, source.F_ID DESC) AS __RowNumber
                    FROM T_OIMMAIN AS source
                ) AS page
                WHERE page.__RowNumber BETWEEN {firstRow} AND {lastRow}
                """).AsNoTracking();
        }

        var pattern = $"%{EscapeLikePattern(search.Trim())}%";
        return dbContext.TOimmains.FromSqlInterpolated($"""
            SELECT page.*
            FROM (
                SELECT source.*, ROW_NUMBER() OVER (ORDER BY source.F_PostDate DESC, source.F_ID DESC) AS __RowNumber
                FROM T_OIMMAIN AS source
                WHERE source.F_MBLNo LIKE {pattern}
                   OR source.F_RefNo LIKE {pattern}
                   OR source.F_AgentRefNo LIKE {pattern}
                   OR source.F_Vessel LIKE {pattern}
            ) AS page
            WHERE page.__RowNumber BETWEEN {firstRow} AND {lastRow}
            """).AsNoTracking();
    }

    private IQueryable<TOihmain> CreateHousePageQuery(
        int masterId,
        string? search,
        int firstRow,
        int lastRow)
    {
        if (string.IsNullOrWhiteSpace(search))
        {
            return dbContext.TOihmains.FromSqlInterpolated($"""
                SELECT page.*
                FROM (
                    SELECT source.*, ROW_NUMBER() OVER (ORDER BY source.F_ID DESC) AS __RowNumber
                    FROM T_OIHMAIN AS source
                    WHERE source.F_OIMBLID = {masterId}
                ) AS page
                WHERE page.__RowNumber BETWEEN {firstRow} AND {lastRow}
                """).AsNoTracking();
        }

        var pattern = $"%{EscapeLikePattern(search.Trim())}%";
        return dbContext.TOihmains.FromSqlInterpolated($"""
            SELECT page.*
            FROM (
                SELECT source.*, ROW_NUMBER() OVER (ORDER BY source.F_ID DESC) AS __RowNumber
                FROM T_OIHMAIN AS source
                WHERE source.F_OIMBLID = {masterId}
                  AND (
                       source.F_HBLNo LIKE {pattern}
                    OR source.F_CustRefNo LIKE {pattern}
                    OR source.F_SName LIKE {pattern}
                    OR source.F_CName LIKE {pattern}
                  )
            ) AS page
            WHERE page.__RowNumber BETWEEN {firstRow} AND {lastRow}
            """).AsNoTracking();
    }

    private static void ApplyMasterRequest(TOimmain master, OceanImportMasterRequest request)
    {
        master.FMblno = Clean(request.MasterBillNumber);
        master.FRefNo = request.ReferenceNumber.Trim();
        master.FAgentRefNo = Clean(request.AgentReferenceNumber);
        master.FSmblno = Clean(request.SubMasterBillNumber);
        master.FMCommodity = Clean(request.Commodity);
        master.FAgent = request.AgentId;
        master.FEta = request.Eta;
        master.FEtd = request.Etd;
        master.FVessel = Clean(request.Vessel);
        master.FVoyage = Clean(request.Voyage);
        master.FSteamShip = request.SteamshipLineId;
        master.FCarrier = request.CarrierId;
        master.FLcode = request.LoadingPortId;
        master.FLoadingPort = Clean(request.LoadingPort);
        master.FDcode = request.DischargePortId;
        master.FDisCharge = Clean(request.DischargePort);
        master.FFcode = request.FinalDestinationId;
        master.FFinalDest = Clean(request.FinalDestination);
        master.FMoveType = Clean(request.MoveType);
        master.FLclfcl = Clean(request.LoadType);
        master.FBranch = Clean(request.Branch);
        master.FOperator = Clean(request.Operator);
        master.FFileClosed = request.IsClosed ? "Y" : string.Empty;
    }

    private static void ApplyHouseRequest(TOihmain house, OceanImportHouseRequest request)
    {
        house.FHblno = request.HouseBillNumber.Trim();
        house.FCustomer = request.CustomerId;
        house.FShipper = request.ShipperId;
        house.FSname = Clean(request.ShipperName);
        house.FConsignee = request.ConsigneeId;
        house.FCname = Clean(request.ConsigneeName);
        house.FNotify = request.NotifyPartyId;
        house.FNname = Clean(request.NotifyPartyName);
        house.FCommodity = Clean(request.Commodity);
        house.FCustRefNo = Clean(request.CustomerReferenceNumber);
        house.FPkgs = request.Packages;
        house.FPunit = Clean(request.PackageUnit);
        house.FCbm = request.CubicMeters;
        house.FKgs = request.Kilograms;
        house.FLbs = request.Pounds;
        house.FFcode = request.FinalDestinationId;
        house.FFinalDest = Clean(request.FinalDestination);
        house.FFeta = request.FinalEta;
        house.FPickupDate = request.PickupDate;
        house.FMoveType = Clean(request.MoveType);
        house.FOperator = Clean(request.Operator);
        house.FFileClosed = request.IsClosed ? "Y" : string.Empty;
    }

    private void ValidateMasterDates(OceanImportMasterRequest request)
    {
        ValidateSmallDateTime(nameof(request.Eta), request.Eta);
        ValidateSmallDateTime(nameof(request.Etd), request.Etd);
        if (request.Eta.HasValue && request.Etd.HasValue && request.Eta < request.Etd)
        {
            ModelState.AddModelError(nameof(request.Eta), "ETA must be on or after ETD.");
        }
    }

    private void ValidateHouseDates(OceanImportHouseRequest request)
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
