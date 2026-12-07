using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PlusWebApi.Contracts.Common;
using PlusWebApi.Contracts.OceanExport;
using PlusWebApi.Data;
using PlusWebApi.Models;

namespace PlusWebApi.Controllers;

[ApiController]
[Route("api/ocean-export")]
public sealed class OceanExportController(PlusDbContext dbContext) : ControllerBase
{
    private const int MaximumPageSize = 100;
    private static readonly DateTime SmallDateTimeMinimum = new(1900, 1, 1);
    private static readonly DateTime SmallDateTimeMaximum = new(2079, 6, 6, 23, 59, 59);

    [HttpGet("masters")]
    [ProducesResponseType<PagedResponse<OceanExportMasterDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResponse<OceanExportMasterDto>>> GetMasters(
        [FromQuery] string? search,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 25,
        CancellationToken cancellationToken = default)
    {
        (page, pageSize) = NormalizePaging(page, pageSize);
        var query = dbContext.TOommains.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(master =>
                master.FMblno.Contains(term) ||
                master.FRefNo.Contains(term) ||
                master.FBookingNo.Contains(term) ||
                master.FVessel.Contains(term));
        }

        var totalCount = await query.CountAsync(cancellationToken);
        var firstRow = ((page - 1) * pageSize) + 1;
        var lastRow = page * pageSize;
        var pageQuery = CreateMasterPageQuery(search, firstRow, lastRow);
        var items = await ProjectMasters(
                pageQuery
                    .OrderByDescending(master => master.FPostDate)
                    .ThenByDescending(master => master.FId))
            .ToListAsync(cancellationToken);

        return Ok(ToPagedResponse(items, page, pageSize, totalCount));
    }

    [HttpGet("masters/{id:int}")]
    [ProducesResponseType<OceanExportMasterDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<OceanExportMasterDto>> GetMaster(
        int id,
        CancellationToken cancellationToken)
    {
        var master = await GetMasterDto(id, cancellationToken);
        return master is null ? NotFound() : Ok(master);
    }

    [HttpPost("masters")]
    [ProducesResponseType<OceanExportMasterDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<OceanExportMasterDto>> CreateMaster(
        OceanExportMasterRequest request,
        CancellationToken cancellationToken)
    {
        ValidateMasterDates(request);
        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }

        var master = new TOommain();
        ApplyMasterRequest(master, request);
        InitializeLegacyStrings(master);
        master.FPostDate = DateTime.Now;
        master.FU1date = DateTime.Now;

        dbContext.TOommains.Add(master);
        await dbContext.SaveChangesAsync(cancellationToken);

        var result = await GetMasterDto(master.FId, cancellationToken);
        return CreatedAtAction(nameof(GetMaster), new { id = master.FId }, result);
    }

    [HttpPut("masters/{id:int}")]
    [ProducesResponseType<OceanExportMasterDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<OceanExportMasterDto>> UpdateMaster(
        int id,
        OceanExportMasterRequest request,
        CancellationToken cancellationToken)
    {
        ValidateMasterDates(request);
        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }

        var master = await dbContext.TOommains.FindAsync([id], cancellationToken);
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
        var master = await dbContext.TOommains.FindAsync([id], cancellationToken);
        if (master is null)
        {
            return NotFound();
        }

        var houseCount = await dbContext.TOohmains.CountAsync(item => item.FOomblid == id, cancellationToken);
        var containerCount = await dbContext.TOomcontainers.CountAsync(item => item.FOomblid == id, cancellationToken);
        var chargeCount = await dbContext.TOomaccts.CountAsync(item => item.FOomblid == id, cancellationToken);
        var pickupCount = await dbContext.TPickupinfos.CountAsync(
            item => item.FTbname == "T_OOMMAIN" && item.FTbid == id,
            cancellationToken);

        if (houseCount + containerCount + chargeCount + pickupCount > 0)
        {
            return ConflictWithDependencies(
                "The ocean export master cannot be deleted while dependent records exist.",
                new { houses = houseCount, containers = containerCount, charges = chargeCount, pickups = pickupCount });
        }

        dbContext.TOommains.Remove(master);
        await dbContext.SaveChangesAsync(cancellationToken);
        return NoContent();
    }

    [HttpGet("masters/{masterId:int}/houses")]
    [ProducesResponseType<PagedResponse<OceanExportHouseDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PagedResponse<OceanExportHouseDto>>> GetHouses(
        int masterId,
        [FromQuery] string? search,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 25,
        CancellationToken cancellationToken = default)
    {
        if (!await dbContext.TOommains.AnyAsync(item => item.FId == masterId, cancellationToken))
        {
            return NotFound();
        }

        (page, pageSize) = NormalizePaging(page, pageSize);
        var query = dbContext.TOohmains.AsNoTracking().Where(house => house.FOomblid == masterId);
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(house =>
                house.FHblno.Contains(term) ||
                house.FExPref.Contains(term) ||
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
    [ProducesResponseType<OceanExportHouseDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<OceanExportHouseDto>> GetHouse(
        int id,
        CancellationToken cancellationToken)
    {
        var house = await GetHouseDto(id, cancellationToken);
        return house is null ? NotFound() : Ok(house);
    }

    [HttpPost("masters/{masterId:int}/houses")]
    [ProducesResponseType<OceanExportHouseDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<OceanExportHouseDto>> CreateHouse(
        int masterId,
        OceanExportHouseRequest request,
        CancellationToken cancellationToken)
    {
        ValidateHouseDates(request);
        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }

        if (!await dbContext.TOommains.AnyAsync(item => item.FId == masterId, cancellationToken))
        {
            return NotFound(new ProblemDetails { Title = "Ocean export master not found." });
        }

        var house = new TOohmain { FOomblid = masterId };
        ApplyHouseRequest(house, request);
        InitializeLegacyStrings(house);
        house.FU1date = DateTime.Now;

        dbContext.TOohmains.Add(house);
        await dbContext.SaveChangesAsync(cancellationToken);

        var result = await GetHouseDto(house.FId, cancellationToken);
        return CreatedAtAction(nameof(GetHouse), new { id = house.FId }, result);
    }

    [HttpPut("houses/{id:int}")]
    [ProducesResponseType<OceanExportHouseDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<OceanExportHouseDto>> UpdateHouse(
        int id,
        OceanExportHouseRequest request,
        CancellationToken cancellationToken)
    {
        ValidateHouseDates(request);
        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }

        var house = await dbContext.TOohmains.FindAsync([id], cancellationToken);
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
        var house = await dbContext.TOohmains.FindAsync([id], cancellationToken);
        if (house is null)
        {
            return NotFound();
        }

        var containerCount = await dbContext.TOohcontainers.CountAsync(item => item.FOohblid == id, cancellationToken);
        var chargeCount = await dbContext.TOohaccts.CountAsync(item => item.FOohblid == id, cancellationToken);
        var purchaseOrderCount = await dbContext.TOohponos.CountAsync(item => item.FOohblid == id, cancellationToken);
        var pickupCount = await dbContext.TPickupinfos.CountAsync(
            item => item.FTbname == "T_OOHMAIN" && item.FTbid == id,
            cancellationToken);

        if (containerCount + chargeCount + purchaseOrderCount + pickupCount > 0)
        {
            return ConflictWithDependencies(
                "The ocean export house cannot be deleted while dependent records exist.",
                new
                {
                    containers = containerCount,
                    charges = chargeCount,
                    purchaseOrders = purchaseOrderCount,
                    pickups = pickupCount
                });
        }

        dbContext.TOohmains.Remove(house);
        await dbContext.SaveChangesAsync(cancellationToken);
        return NoContent();
    }

    private IQueryable<OceanExportMasterDto> ProjectMasters(IQueryable<TOommain> query) =>
        query.Select(master => new OceanExportMasterDto(
            master.FId,
            master.FMblno,
            master.FRefNo,
            master.FBookingNo,
            master.FAgent,
            master.FEta,
            master.FEtd,
            master.FCutOffDate,
            master.FVessel,
            master.FVoyage,
            master.FCarrier,
            master.FLoadingPort,
            master.FDisCharge,
            master.FPlofrec,
            master.FPlofdel,
            master.FMoveType,
            master.FLclfcl,
            master.FBranch,
            master.FOperator,
            master.FFileClosed == "Y",
            dbContext.TOohmains.Count(house => house.FOomblid == master.FId),
            dbContext.TOomcontainers.Count(container => container.FOomblid == master.FId),
            dbContext.TOomaccts.Count(charge => charge.FOomblid == master.FId)));

    private IQueryable<OceanExportHouseDto> ProjectHouses(IQueryable<TOohmain> query) =>
        query.Select(house => new OceanExportHouseDto(
            house.FId,
            house.FOomblid,
            house.FHblno,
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
            house.FCbm,
            house.FKgs,
            house.FLbs,
            house.FPlofrec,
            house.FPlofdel,
            house.FFinalDest,
            house.FIssueDate,
            house.FOnboardDate,
            house.FMoveType,
            house.FOperator,
            house.FFileClosed == "Y",
            dbContext.TOohcontainers.Count(container => container.FOohblid == house.FId),
            dbContext.TOohaccts.Count(charge => charge.FOohblid == house.FId),
            dbContext.TOohponos.Count(order => order.FOohblid == house.FId)));

    private Task<OceanExportMasterDto?> GetMasterDto(int id, CancellationToken cancellationToken) =>
        ProjectMasters(dbContext.TOommains.AsNoTracking().Where(master => master.FId == id))
            .SingleOrDefaultAsync(cancellationToken);

    private Task<OceanExportHouseDto?> GetHouseDto(int id, CancellationToken cancellationToken) =>
        ProjectHouses(dbContext.TOohmains.AsNoTracking().Where(house => house.FId == id))
            .SingleOrDefaultAsync(cancellationToken);

    private IQueryable<TOommain> CreateMasterPageQuery(string? search, int firstRow, int lastRow)
    {
        if (string.IsNullOrWhiteSpace(search))
        {
            return dbContext.TOommains.FromSqlInterpolated($"""
                SELECT page.*
                FROM (
                    SELECT source.*, ROW_NUMBER() OVER (ORDER BY source.F_PostDate DESC, source.F_ID DESC) AS __RowNumber
                    FROM T_OOMMAIN AS source
                ) AS page
                WHERE page.__RowNumber BETWEEN {firstRow} AND {lastRow}
                """).AsNoTracking();
        }

        var pattern = $"%{EscapeLikePattern(search.Trim())}%";
        return dbContext.TOommains.FromSqlInterpolated($"""
            SELECT page.*
            FROM (
                SELECT source.*, ROW_NUMBER() OVER (ORDER BY source.F_PostDate DESC, source.F_ID DESC) AS __RowNumber
                FROM T_OOMMAIN AS source
                WHERE source.F_MBLNo LIKE {pattern}
                   OR source.F_RefNo LIKE {pattern}
                   OR source.F_BookingNo LIKE {pattern}
                   OR source.F_Vessel LIKE {pattern}
            ) AS page
            WHERE page.__RowNumber BETWEEN {firstRow} AND {lastRow}
            """).AsNoTracking();
    }

    private IQueryable<TOohmain> CreateHousePageQuery(
        int masterId,
        string? search,
        int firstRow,
        int lastRow)
    {
        if (string.IsNullOrWhiteSpace(search))
        {
            return dbContext.TOohmains.FromSqlInterpolated($"""
                SELECT page.*
                FROM (
                    SELECT source.*, ROW_NUMBER() OVER (ORDER BY source.F_ID DESC) AS __RowNumber
                    FROM T_OOHMAIN AS source
                    WHERE source.F_OOMBLID = {masterId}
                ) AS page
                WHERE page.__RowNumber BETWEEN {firstRow} AND {lastRow}
                """).AsNoTracking();
        }

        var pattern = $"%{EscapeLikePattern(search.Trim())}%";
        return dbContext.TOohmains.FromSqlInterpolated($"""
            SELECT page.*
            FROM (
                SELECT source.*, ROW_NUMBER() OVER (ORDER BY source.F_ID DESC) AS __RowNumber
                FROM T_OOHMAIN AS source
                WHERE source.F_OOMBLID = {masterId}
                  AND (
                       source.F_HBLNo LIKE {pattern}
                    OR source.F_ExPref LIKE {pattern}
                    OR source.F_SName LIKE {pattern}
                    OR source.F_CName LIKE {pattern}
                  )
            ) AS page
            WHERE page.__RowNumber BETWEEN {firstRow} AND {lastRow}
            """).AsNoTracking();
    }

    private static void ApplyMasterRequest(TOommain master, OceanExportMasterRequest request)
    {
        master.FMblno = Clean(request.MasterBillNumber);
        master.FRefNo = request.ReferenceNumber.Trim();
        master.FSmblno = Clean(request.SubMasterBillNumber);
        master.FBookingNo = Clean(request.BookingNumber);
        master.FAgent = request.AgentId;
        master.FEta = request.Eta;
        master.FEtd = request.Etd;
        master.FCutOffDate = request.CutOffDate;
        master.FVessel = Clean(request.Vessel);
        master.FVoyage = Clean(request.Voyage);
        master.FSteamShip = request.SteamshipLineId;
        master.FCarrier = request.CarrierId;
        master.FLcode = request.LoadingPortId;
        master.FLoadingPort = Clean(request.LoadingPort);
        master.FDcode = request.DischargePortId;
        master.FDisCharge = Clean(request.DischargePort);
        master.FPlofrec = Clean(request.PlaceOfReceipt);
        master.FPlofdel = Clean(request.PlaceOfDelivery);
        master.FMoveType = Clean(request.MoveType);
        master.FLclfcl = Clean(request.LoadType);
        master.FBltype = Clean(request.BillOfLadingType);
        master.FBranch = Clean(request.Branch);
        master.FOperator = Clean(request.Operator);
        master.FFileClosed = request.IsClosed ? "Y" : string.Empty;
    }

    private static void ApplyHouseRequest(TOohmain house, OceanExportHouseRequest request)
    {
        house.FHblno = request.HouseBillNumber.Trim();
        house.FCustomer = request.CustomerId;
        house.FShipper = request.ShipperId;
        house.FSname = Clean(request.ShipperName);
        house.FConsignee = request.ConsigneeId;
        house.FCname = Clean(request.ConsigneeName);
        house.FNotify = request.NotifyPartyId;
        house.FNname = Clean(request.NotifyPartyName);
        house.FAgent = request.AgentId;
        house.FCommodity = Clean(request.Commodity);
        house.FPkgs = request.Packages;
        house.FPunit = Clean(request.PackageUnit);
        house.FCbm = request.CubicMeters;
        house.FKgs = request.Kilograms;
        house.FLbs = request.Pounds;
        house.FPlofrec = Clean(request.PlaceOfReceipt);
        house.FPlofdel = Clean(request.PlaceOfDelivery);
        house.FFinalDest = Clean(request.FinalDestination);
        house.FIssueDate = request.IssueDate;
        house.FOnboardDate = request.OnboardDate;
        house.FMoveType = Clean(request.MoveType);
        house.FLclfcl = Clean(request.LoadType);
        house.FOperator = Clean(request.Operator);
        house.FFileClosed = request.IsClosed ? "Y" : string.Empty;
    }

    private void ValidateMasterDates(OceanExportMasterRequest request)
    {
        ValidateSmallDateTime(nameof(request.Eta), request.Eta);
        ValidateSmallDateTime(nameof(request.Etd), request.Etd);
        ValidateSmallDateTime(nameof(request.CutOffDate), request.CutOffDate);
        if (request.Eta.HasValue && request.Etd.HasValue && request.Eta < request.Etd)
        {
            ModelState.AddModelError(nameof(request.Eta), "ETA must be on or after ETD.");
        }
    }

    private void ValidateHouseDates(OceanExportHouseRequest request)
    {
        ValidateSmallDateTime(nameof(request.IssueDate), request.IssueDate);
        ValidateSmallDateTime(nameof(request.OnboardDate), request.OnboardDate);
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
