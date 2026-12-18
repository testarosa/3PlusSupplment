using System.Data;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PlusWebApi.Contracts.OceanInbound;
using PlusWebApi.Data;
using PlusWebApi.Models;
using PlusWebApi.Services;

namespace PlusWebApi.Controllers;

[ApiController]
[ResponseCache(NoStore=true, Location=ResponseCacheLocation.None)]
[Route("api/ocean-inbound")]
public sealed class OceanInboundWorkspaceController(PlusDbContext db, IConfiguration configuration) : ControllerBase
{
    [HttpGet("schema")]
    public IActionResult GetSchema() => Ok(new OceanInboundDocuments(db).Schema());

    [HttpGet("companies")]
    public async Task<IActionResult> Companies([FromQuery]string? search,[FromQuery]bool includeContact,CancellationToken token,[FromQuery]bool exactOnly=false)
    {
        var term=search?.Trim();if(string.IsNullOrEmpty(term))return Ok(Array.Empty<object>());
        if(term.Length>100)return BadRequest(new ProblemDetails{Title="Use a shorter company search."});
        if(exactOnly)
            return Ok(await db.TCompanies.AsNoTracking()
                .AnyAsync(company=>company.FSname==term||company.FFname==term,token));
        var matches=db.TCompanies.AsNoTracking().Where(company=>company.FSname.StartsWith(term)||company.FFname.StartsWith(term))
            .OrderBy(company=>company.FSname).ThenBy(company=>company.FId).Take(15);
        if(!includeContact)
            return Ok(await matches.Select(company=>new {id=company.FId,name=company.FSname,fullName=company.FFname,bondNumber=company.FBondNo}).ToListAsync(token));

        return Ok(await CompanyContacts(db,matches,token));
    }
    internal sealed record CompanyContact(int Id,string Name,string FullName,string? BondNumber,string? FirmCode,
        string? Address,string? City,string? State,string? PostalCode,string? Country,string? Phone,string? Fax);
    internal static Task<List<CompanyContact>> CompanyContacts(PlusDbContext db,IQueryable<TCompany> matches,CancellationToken token)
    {
        return (from company in matches
            from contact in db.TCompanycontacts.AsNoTracking()
                .Where(contact=>contact.FCompanyId==company.FId)
                .OrderByDescending(contact=>contact.FPrimary=="1"||contact.FPrimary=="Y")
                .ThenBy(contact=>contact.FId).Take(1).DefaultIfEmpty()
            orderby company.FSname,company.FId
            select new CompanyContact(company.FId,company.FSname,company.FFname,company.FBondNo,company.FIatano,
                company.FAddr,company.FCity,company.FState,company.FZipCode,company.FCountry,
                contact==null?null:contact.FPhone,contact==null?null:contact.FFax)).ToListAsync(token);
    }
    [HttpGet("carrier-by-scac")]
    public async Task<IActionResult> CarrierByScac([FromQuery]string? scac,CancellationToken token)
    {
        var code=scac?.Trim().ToUpperInvariant();
        if(code is null||code.Length!=4||code.Any(character=>character<'A'||character>'Z'))return new JsonResult(null);
        var matches=await (from scacEntry in db.TCodescacs.AsNoTracking()
            join company in db.TCompanies.AsNoTracking() on scacEntry.FCompanyId equals company.FId
            where scacEntry.FCode==code&&company.FId>0
            select new {id=company.FId,name=company.FSname,fullName=company.FFname,bondNumber=company.FBondNo})
            .Distinct().Take(2).ToListAsync(token);
        if(matches.Count==0){
            // Legacy SCAC rows often contain a carrier name without a company ID.
            // Only a unique exact company name can supply the missing association.
            matches=await (from scacEntry in db.TCodescacs.AsNoTracking()
                from company in db.TCompanies.AsNoTracking()
                where scacEntry.FCode==code&&scacEntry.FCompanyId<=0&&scacEntry.FCarrierName!=""&&company.FId>0&&
                    (company.FSname==scacEntry.FCarrierName||company.FFname==scacEntry.FCarrierName)
                select new {id=company.FId,name=company.FSname,fullName=company.FFname,bondNumber=company.FBondNo})
                .Distinct().Take(2).ToListAsync(token);
        }
        return new JsonResult(matches.Count==1?matches[0]:null);
    }

    [HttpGet("vessels")]
    public async Task<IActionResult> Vessels([FromQuery]string? search,CancellationToken token)
    {
        var term=search?.Trim();if(string.IsNullOrEmpty(term)||term.Length<2)return Ok(Array.Empty<object>());
        if(term.Length>100)return BadRequest(new ProblemDetails{Title="Use a shorter vessel search."});
        return Ok(await db.TCodevessels.AsNoTracking()
            .Where(vessel=>vessel.FVesselName.StartsWith(term))
            .OrderBy(vessel=>vessel.FVesselName)
            .Select(vessel=>new {name=vessel.FVesselName,country=vessel.FCountry,lloyds=vessel.FLloyds}).Take(15).ToListAsync(token));
    }

    [HttpGet("ports")]
    public async Task<IActionResult> Ports([FromQuery]string? search,CancellationToken token)
    {
        var term=search?.Trim();if(string.IsNullOrEmpty(term)||term.Length<2)return Ok(Array.Empty<object>());
        if(term.Length>100)return BadRequest(new ProblemDetails{Title="Use a shorter port search."});
        return Ok(await db.TCodeoceanports.AsNoTracking()
            .Where(port=>port.FPortName.StartsWith(term)||port.FCode.StartsWith(term))
            .OrderBy(port=>port.FPortName).ThenBy(port=>port.FCode).ThenBy(port=>port.FId)
            .Select(port=>new {id=port.FId,code=port.FCode,name=port.FPortName}).Take(15).ToListAsync(token));
    }

    [HttpGet("billing-codes")]
    public async Task<IActionResult> BillingCodes([FromQuery]string? search,CancellationToken token)
    {
        var term=search?.Trim();if(string.IsNullOrEmpty(term))return Ok(Array.Empty<object>());
        if(term.Length>100)return BadRequest(new ProblemDetails{Title="Use a shorter charge search."});
        return Ok(await db.TCodecharges.AsNoTracking().Where(charge=>charge.FCode.StartsWith(term)||charge.FDescription.StartsWith(term))
            .OrderBy(charge=>charge.FCode).Select(charge=>new {code=charge.FCode,description=charge.FDescription}).Take(15).ToListAsync(token));
    }

    [HttpGet("shipments")]
    public async Task<IActionResult> Search([FromQuery]string? search,[FromQuery]string? status,[FromQuery]string? vessel,[FromQuery]int page=1,[FromQuery]int pageSize=20,CancellationToken token=default)
    {
        if (ValidateShipmentReader(out var actor) is { } rejected) return rejected;
        var branch = await FindOperatorBranch(actor, token);
        if (string.IsNullOrWhiteSpace(branch))
            return Problem(title: "Your PLUS user needs a branch to search ocean inbound shipments.", statusCode: 403);

        var term=search?.Trim();if(term?.Length>100)return BadRequest(new ProblemDetails{Title="Use a search of 100 characters or fewer."});
        var vesselTerm=vessel?.Trim();if(vesselTerm?.Length>100)return BadRequest(new ProblemDetails{Title="Use a vessel search of 100 characters or fewer."});
        page=Math.Clamp(page,1,100000);pageSize=Math.Clamp(pageSize,1,100);
        var query=db.TOimmains.AsNoTracking().Where(master=>master.FBranch==branch);
        if(!string.IsNullOrEmpty(vesselTerm))query=query.Where(master=>master.FVessel.Contains(vesselTerm));
        if(status=="open")query=query.Where(master=>master.FFileClosed!="Y"&&master.FFileClosed!="1"&&master.FFileClosed!="T");
        if(!string.IsNullOrEmpty(term))query=query.Where(master=>master.FRefNo.Contains(term)||master.FMblno.Contains(term)||master.FAgentRefNo.Contains(term)||master.FVessel.Contains(term)||
            db.TOihmains.Any(house=>house.FOimblid==master.FId&&house.FHblno.Contains(term))||db.TOimcontainers.Any(container=>container.FOimblid==master.FId&&container.FContainerNo.Contains(term)));
        var totalCount=await query.CountAsync(token);
        var previous=query.OrderByDescending(master=>master.FPostDate).ThenByDescending(master=>master.FId).Take((page-1)*pageSize).Select(master=>master.FId);
        var items=await query.Where(master=>!previous.Contains(master.FId)).OrderByDescending(master=>master.FPostDate).ThenByDescending(master=>master.FId).Take(pageSize)
            .Select(master=>new {
                id=master.FId,reference=master.FRefNo,masterBill=master.FMblno,vessel=master.FVessel,voyage=master.FVoyage,
                loadingPort=master.FLoadingPort,dischargePort=master.FDisCharge,etd=master.FEtd,eta=master.FEta,finalEta=master.FFeta,postDate=master.FPostDate,branch=master.FBranch,
                scheduleRevision=OceanInboundScheduleUpdates.Revision(master.FId,master.FVessel,master.FEta,master.FFeta,master.FU2id,master.FU2date),
                agent=db.TCompanies.Where(company=>company.FId==master.FAgent).Select(company=>company.FSname).FirstOrDefault(),
                closed=master.FFileClosed=="Y"||master.FFileClosed=="1"||master.FFileClosed=="T",
                houseCount=db.TOihmains.Count(house=>house.FOimblid==master.FId),containerCount=db.TOimcontainers.Count(container=>container.FOimblid==master.FId),
            }).ToListAsync(token);
        return Ok(new {items,branch,page,pageSize,totalCount,totalPages=(int)Math.Ceiling((double)totalCount/pageSize)});
    }

    [HttpGet("shipments/{id:int}/summary-facts")]
    public async Task<IActionResult> GetSummaryFacts(int id, CancellationToken token)
    {
        if (ValidateShipmentReader(out var actor) is { } rejected) return rejected;
        var branch = await FindOperatorBranch(actor, token);
        if (string.IsNullOrWhiteSpace(branch))
            return Problem(title: "Your PLUS user needs a branch to review shipments.", statusCode: 403);

        var facts = await db.TOimmains.AsNoTracking()
            .Where(master => master.FId == id && master.FBranch == branch)
            .Select(master => new
            {
                reference = master.FRefNo,
                masterBill = master.FMblno,
                branch = master.FBranch,
                vessel = master.FVessel,
                voyage = master.FVoyage,
                loadingPort = master.FLoadingPort,
                dischargePort = master.FDisCharge,
                finalDestination = master.FFinalDest,
                etd = master.FEtd,
                eta = master.FEta,
                finalEta = master.FFeta,
                moveType = master.FMoveType,
                commodity = master.FMCommodity,
                agent = db.TCompanies.Where(company => company.FId == master.FAgent).Select(company => company.FSname).FirstOrDefault(),
                closed = master.FFileClosed == "Y" || master.FFileClosed == "1" || master.FFileClosed == "T",
                freightHold = master.FOfrtHold == "Y" || master.FOfrtHold == "1" || master.FOfrtHold == "T",
                houseCount = db.TOihmains.Count(house => house.FOimblid == master.FId),
                housesWithoutCustomer = db.TOihmains.Count(house => house.FOimblid == master.FId && house.FCustomer <= 0),
                houses = db.TOihmains.Where(house => house.FOimblid == master.FId)
                    .OrderBy(house => house.FHblno).ThenBy(house => house.FId)
                    .Select(house => new
                    {
                        houseBill = house.FHblno,
                        customer = db.TCompanies.Where(company => company.FId == house.FCustomer)
                            .Select(company => company.FSname).FirstOrDefault(),
                        closed = house.FFileClosed == "Y" || house.FFileClosed == "1" || house.FFileClosed == "T",
                        brokerRecorded = house.FBroker > 0 || (house.FBname != null && house.FBname.Trim() != ""),
                        finalDestination = house.FFinalDest,
                        finalEta = house.FFeta,
                        releaseDate = house.FRlsdate,
                        lastFreeDay = house.FLastFreeday,
                        commodity = house.FCommodity,
                        packages = house.FPkgs,
                        packageUnit = house.FPunit,
                        grossKgs = house.FKgs,
                        volumeCbm = house.FCbm,
                        containerCount = db.TOihcontainers.Where(allocation => allocation.FOihblid == house.FId &&
                            db.TOimcontainers.Any(container => container.FId == allocation.FOimcntId && container.FOimblid == house.FOimblid))
                            .Select(allocation => allocation.FOimcntId).Distinct().Count()
                    }).ToList(),
                containerCount = db.TOimcontainers.Count(container => container.FOimblid == master.FId),
            }).SingleOrDefaultAsync(token);
        return facts is null
            ? NotFound(new ProblemDetails { Title = "Shipment not found in your branch." })
            : Ok(facts);
    }

    [HttpGet("shipments/{id:int}/houses/{houseId:int}/summary-facts")]
    public async Task<IActionResult> GetHouseSummaryFacts(int id, int houseId, CancellationToken token)
    {
        if (ValidateShipmentReader(out var actor) is { } rejected) return rejected;
        var branch = await FindOperatorBranch(actor, token);
        if (string.IsNullOrWhiteSpace(branch))
            return Problem(title: "Your PLUS user needs a branch to review house bills.", statusCode: 403);

        var facts = await (from house in db.TOihmains.AsNoTracking()
            join master in db.TOimmains.AsNoTracking() on house.FOimblid equals master.FId
            where house.FId == houseId && master.FId == id && master.FBranch == branch
            select new
            {
                reference = master.FRefNo,
                masterBill = master.FMblno,
                houseBill = house.FHblno,
                branch = master.FBranch,
                vessel = master.FVessel,
                voyage = master.FVoyage,
                loadingPort = master.FLoadingPort,
                dischargePort = master.FDisCharge,
                etd = master.FEtd,
                eta = master.FEta,
                finalDestination = house.FFinalDest,
                finalEta = house.FFeta,
                commodity = house.FCommodity,
                packages = house.FPkgs,
                packageUnit = house.FPunit,
                grossKgs = house.FKgs,
                volumeCbm = house.FCbm,
                customer = db.TCompanies.Where(company => company.FId == house.FCustomer).Select(company => company.FSname).FirstOrDefault(),
                brokerRecorded = house.FBroker > 0 || (house.FBname != null && house.FBname.Trim() != ""),
                closed = house.FFileClosed == "Y" || house.FFileClosed == "1" || house.FFileClosed == "T",
                releaseDate = house.FRlsdate,
                lastFreeDay = house.FLastFreeday,
                containerCount = db.TOihcontainers.Where(allocation => allocation.FOihblid == house.FId &&
                    db.TOimcontainers.Any(container => container.FId == allocation.FOimcntId && container.FOimblid == master.FId))
                    .Select(allocation => allocation.FOimcntId).Distinct().Count()
            }).SingleOrDefaultAsync(token);
        return facts is null
            ? NotFound(new ProblemDetails { Title = "House B/L not found on this shipment in your branch." })
            : Ok(facts);
    }

    private IActionResult? ValidateShipmentReader(out string actor)
    {
        actor = Request.Headers["X-AP-Operator"].ToString();
        var key = configuration["AccountsPayable:PortalWriteKey"];
        if (string.IsNullOrWhiteSpace(key)) return Problem(title: "Shipment lookup is not configured.", statusCode: 503);
        if (!CryptographicOperations.FixedTimeEquals(Encoding.UTF8.GetBytes(key), Encoding.UTF8.GetBytes(Request.Headers["X-AP-Write-Key"].ToString())))
            return StatusCode(403);
        if (string.IsNullOrWhiteSpace(actor) || actor.Length > 10 || actor.Any(char.IsControl))
            return BadRequest(new ProblemDetails { Title = "A valid signed-in employee ID is required." });
        return null;
    }

    private Task<string?> FindOperatorBranch(string actor, CancellationToken token) =>
        db.TUsers.AsNoTracking().Where(user => user.FUserId == actor).Select(user => user.FBranch).SingleOrDefaultAsync(token);

    [HttpGet("container-allocation")]
    public async Task<IActionResult> ContainerAllocation([FromQuery]string? reference,[FromQuery]string? container,CancellationToken token)
    {
        if (ValidateShipmentReader(out var actor) is { } rejected) return rejected;
        var branch = await FindOperatorBranch(actor, token);
        if (string.IsNullOrWhiteSpace(branch))
            return Problem(title: "Your PLUS user needs a branch to search ocean inbound shipments.", statusCode: 403);
        var term=reference?.Trim();var containerNo=container?.Trim();
        if(string.IsNullOrWhiteSpace(term)||term.Length>100||containerNo?.Length>100)return BadRequest(new ProblemDetails{Title="Enter a master reference and optional container number of 100 characters or fewer."});
        var masters=await db.TOimmains.AsNoTracking().Where(master=>master.FBranch==branch&&master.FRefNo==term).Select(master=>new {id=master.FId,reference=master.FRefNo,masterBill=master.FMblno,branch=master.FBranch}).Take(2).ToListAsync(token);
        if(masters.Count==0)return NotFound(new ProblemDetails{Title="No master shipment has this reference."});
        if(masters.Count!=1)return Conflict(new ProblemDetails{Title="The reference matches more than one master shipment."});
        var master=masters[0];
        var query=from house in db.TOihmains.AsNoTracking()
            join allocation in db.TOihcontainers.AsNoTracking() on house.FId equals allocation.FOihblid
            join box in db.TOimcontainers.AsNoTracking() on allocation.FOimcntId equals box.FId
            where house.FOimblid==master.id&&box.FOimblid==master.id
            select new {allocation,house,box};
        if(!string.IsNullOrEmpty(containerNo))query=query.Where(row=>row.box.FContainerNo==containerNo);
        var rows=await query.OrderBy(row=>row.allocation.FId).Select(row=>new ContainerPackageSource(row.allocation.FId,row.house.FId,row.house.FHblno,row.house.FCustomer,row.box.FId,row.box.FContainerNo,row.allocation.FPkgs)).Take(10001).ToListAsync(token);
        if(rows.Count>10000)return BadRequest(new ProblemDetails{Title="This master has too many allocations. Select one container."});
        if(rows.Count==0)return NotFound(new ProblemDetails{Title="No house-container package allocations match this master and container."});
        try{
            var groups=OceanContainerAllocations.Group(rows);
            var ids=groups.SelectMany(group=>group.Customers).Select(customer=>customer.CustomerId).Distinct().ToList();
            var customers=await db.TCompanies.AsNoTracking().Where(company=>ids.Contains(company.FId)&&company.FId>0).Select(company=>new {id=company.FId,name=company.FSname,fullName=company.FFname}).ToListAsync(token);
            return Ok(new {master,containers=groups.Select(group=>new {group.ContainerNo,group.ContainerId,group.Packages,group.Customers,revision=OceanContainerAllocations.Revision(master.id,master.reference,master.masterBill,master.branch,rows.Where(row=>row.ContainerNo.Trim().ToUpper()==group.ContainerNo))}),customers,revision=OceanContainerAllocations.Revision(master.id,master.reference,master.masterBill,master.branch,rows)});
        }catch(InboundValidationException error){return BadRequest(new ProblemDetails{Title=error.Message});}
    }

    [HttpPost("shipments/schedule")]
    public async Task<IActionResult> UpdateSchedule(InboundScheduleRequest request,CancellationToken token)
    {
        var key=configuration["AccountsPayable:PortalWriteKey"];
        if(string.IsNullOrWhiteSpace(key))return Problem(title:"Shipment saving is not configured.",statusCode:503);
        if(!CryptographicOperations.FixedTimeEquals(Encoding.UTF8.GetBytes(key),Encoding.UTF8.GetBytes(Request.Headers["X-AP-Write-Key"].ToString())))return StatusCode(403);
        var actor=Request.Headers["X-AP-Operator"].ToString();
        if(string.IsNullOrWhiteSpace(actor)||actor.Length>10||actor.Any(char.IsControl))return BadRequest(new ProblemDetails{Title="A valid signed-in employee ID is required."});
        try {OceanInboundScheduleUpdates.ValidateRequest(request);}
        catch(InboundValidationException error){return BadRequest(new ProblemDetails{Title=error.Message});}
        await using var transaction=await db.Database.BeginTransactionAsync(IsolationLevel.Serializable,token);
        try {
            var ids=request.Shipments.Select(row=>row.Id).ToList();
            var masters=await db.TOimmains.Where(master=>ids.Contains(master.FId)).OrderBy(master=>master.FId).ToListAsync(token);
            OceanInboundScheduleUpdates.Apply(request,masters,actor,DateTime.Now);
            await db.SaveChangesAsync(token);await transaction.CommitAsync(token);
            return Ok(new {updatedCount=masters.Count});
        }catch(InboundValidationException error){await transaction.RollbackAsync(token);return BadRequest(new ProblemDetails{Title=error.Message});}
        catch(InboundScheduleConflictException error){await transaction.RollbackAsync(token);return Conflict(new ProblemDetails{Title=error.Message});}
        catch(DbUpdateException){await transaction.RollbackAsync(token);return Conflict(new ProblemDetails{Title="PLUS rejected a conflicting date update. Reload the list before retrying."});}
    }

    [HttpGet("shipments/{id:int}")]
    public async Task<IActionResult> Get(int id,CancellationToken token)
    {
        try {
            var service=new OceanInboundDocuments(db);var graph=await service.Load(id,false,token);
            return graph is null?NotFound(new ProblemDetails{Title="Ocean inbound shipment not found."}):Ok(await service.Snapshot(graph,token));
        }catch(InboundValidationException error){return BadRequest(new ProblemDetails{Title=error.Message});}
    }

    [HttpPost("shipments")]
    public Task<IActionResult> Create(InboundDocument request,CancellationToken token)=>Save(null,request,token);
    [HttpPut("shipments/{id:int}")]
    public Task<IActionResult> Update(int id,InboundDocument request,CancellationToken token)=>Save(id,request,token);

    private async Task<IActionResult> Save(int? id,InboundDocument request,CancellationToken token)
    {
        var key=configuration["AccountsPayable:PortalWriteKey"];
        if(string.IsNullOrWhiteSpace(key))return Problem(title:"Shipment saving is not configured.",statusCode:503);
        if(!CryptographicOperations.FixedTimeEquals(Encoding.UTF8.GetBytes(key),Encoding.UTF8.GetBytes(Request.Headers["X-AP-Write-Key"].ToString())))return StatusCode(403);
        var actor=Request.Headers["X-AP-Operator"].ToString();
        if(string.IsNullOrWhiteSpace(actor)||actor.Length>10||actor.Any(char.IsControl))return BadRequest(new ProblemDetails{Title="A valid signed-in employee ID is required."});
        await using var transaction=await db.Database.BeginTransactionAsync(IsolationLevel.Serializable,token);
        try {
            var service=new OceanInboundDocuments(db);var graph=id.HasValue?await service.Load(id.Value,true,token):null;
            if(id.HasValue&&graph is null)return NotFound(new ProblemDetails{Title="Ocean inbound shipment not found."});
            if(graph is not null&&(request.Revision is null||request.Revision!=OceanInboundDocuments.Revision(graph)))
                return Conflict(new ProblemDetails{Title="This shipment changed in PLUS. Reload it and apply your changes again."});
            OceanInboundDocuments.ValidateShape(request,graph);
            var creating=graph is null;graph??=new InboundGraph{Master=OceanInboundDocuments.New<TOimmain>()};
            Guid creationKey=default;
            if(creating){
                if(!Guid.TryParse(request.Master.Key,out creationKey))throw new InboundValidationException("A valid new-shipment request ID is required.");
                var prior=await db.TOimmains.AsNoTracking().Where(master=>master.Rowguid==creationKey).Select(master=>new {master.FId,master.FRefNo}).SingleOrDefaultAsync(token);
                if(prior is not null)return Conflict(new ProblemDetails{Title=$"This creation request already produced shipment {prior.FRefNo}. Open it from the list before trying again."});
                graph.Master.Rowguid=creationKey;
            }
            var wasClosed=OceanInboundDocuments.Flag(graph.Master.FFileClosed);
            service.Apply(graph.Master,request.Master,OceanInboundSchema.Master);
            var now=DateTime.Now;
            if(creating){
                var branch=await FindOperatorBranch(actor,token);
                if(string.IsNullOrWhiteSpace(branch))throw new InboundValidationException("The signed-in PLUS user needs a branch before creating a shipment.");
                var duplicate=await db.TOimmains.AsNoTracking().Where(master=>master.FBranch==branch&&master.FMblno.Trim().ToUpper()==graph.Master.FMblno.Trim().ToUpper()).Select(master=>new {master.FId,master.FRefNo}).FirstOrDefaultAsync(token);
                if(duplicate is not null)return Conflict(new ProblemDetails{Title=$"Master B/L already exists as {duplicate.FRefNo} (ID {duplicate.FId}). Open that shipment to add house bills; no new shipment was created."});
                graph.Master.FBranch=branch;graph.Master.FRefNo=await AllocateReference(branch,token);
                if(graph.Master.FRefNo.Length>20||await db.TOimmains.AnyAsync(master=>master.FRefNo==graph.Master.FRefNo,token))
                    throw new InboundValidationException("The generated reference conflicts with an existing shipment or exceeds the PLUS reference limit. Ask an administrator to review the reference counter.");
                graph.Master.FU1id=actor;graph.Master.FU1date=now;graph.Master.FOperator=actor;
                graph.Master.FPostDate??=DateTime.Today;db.TOimmains.Add(graph.Master);
            }
            graph.Master.FU2id=actor;graph.Master.FU2date=now;
            if(wasClosed!=OceanInboundDocuments.Flag(graph.Master.FFileClosed))graph.Master.FClosedBy=OceanInboundDocuments.Flag(graph.Master.FFileClosed)?actor:"";
            await db.SaveChangesAsync(token);
            var masterId=graph.Master.FId;
            if(creating)db.TMemos.Add(OceanInboundCreation.History(masterId,"T_OIMMAIN",actor,now));
            var containerMap=new Dictionary<string,TOimcontainer>(StringComparer.Ordinal);
            foreach(var row in request.Containers){
                var entity=row.Id>0?graph.Containers.Single(container=>container.FId==row.Id):OceanInboundDocuments.New<TOimcontainer>();
                service.Apply(entity,row,OceanInboundSchema.Container);entity.FOimblid=masterId;
                if(row.Id==0)db.TOimcontainers.Add(entity);containerMap.Add(row.Key,entity);
            }
            // Save master containers first so every house allocation uses a real ID in this same transaction.
            await db.SaveChangesAsync(token);
            Sync(graph.Charges,request.Charges,OceanInboundSchema.MasterCharge,service,(entity)=>entity.FOimblid=masterId);
            foreach(var houseRow in request.Houses){
                var house=houseRow.Id>0?graph.Houses.Single(house=>house.FId==houseRow.Id):OceanInboundDocuments.New<TOihmain>();
                var previousRelease=house.FRlsdate;var houseWasClosed=OceanInboundDocuments.Flag(house.FFileClosed);
                service.Apply(house,houseRow,OceanInboundSchema.House);house.FOimblid=masterId;
                if(houseRow.Id==0){house.FU1id=actor;house.FU1date=now;house.FOperator=actor;db.TOihmains.Add(house);}
                house.FU2id=actor;house.FU2date=now;if(houseWasClosed!=OceanInboundDocuments.Flag(house.FFileClosed))house.FClosedBy=OceanInboundDocuments.Flag(house.FFileClosed)?actor:"";
                if(previousRelease!=house.FRlsdate)house.FReleaseBy=house.FRlsdate.HasValue?actor:"";
                await db.SaveChangesAsync(token);
                Sync(graph.Allocations.Where(row=>row.FOihblid==house.FId).ToList(),houseRow.Containers,OceanInboundSchema.Allocation,service,(entity,row)=>{
                    entity.FOihblid=house.FId;entity.FOimcntId=containerMap[row.ContainerKey!].FId;
                });
                Sync(graph.HouseCharges.Where(row=>row.FOihblid==house.FId).ToList(),houseRow.Charges,OceanInboundSchema.HouseCharge,service,entity=>entity.FOihblid=house.FId);
                Sync(graph.Goods.Where(row=>row.FOihblid==house.FId).ToList(),houseRow.Goods,OceanInboundSchema.Goods,service,(entity,row)=>{
                    entity.FOihblid=house.FId;entity.FCntrlinkId=string.IsNullOrEmpty(row.ContainerKey)?0:containerMap[row.ContainerKey].FId;
                });
                if(houseRow.Id==0){
                    var allocated=houseRow.Containers.Select(row=>containerMap[row.ContainerKey!].FId);
                    var covered=houseRow.Goods.Where(row=>!string.IsNullOrEmpty(row.ContainerKey)).Select(row=>containerMap[row.ContainerKey!].FId);
                    db.TOihponos.AddRange(OceanInboundCreation.DefaultGoods(house.FId,allocated,covered));
                    db.TMemos.Add(OceanInboundCreation.History(house.FId,"T_OIHMAIN",actor,now));
                }
                house.FSelectContainer=houseRow.Containers.Count>0?"1":"";
            }
            // Detail removals are applied before deleting now-unreferenced master containers.
            await service.ValidateLookups(token);await db.SaveChangesAsync(token);
            db.TOimcontainers.RemoveRange(graph.Containers.Where(entity=>!request.Containers.Any(row=>row.Id==entity.FId)));
            await db.SaveChangesAsync(token);await transaction.CommitAsync(token);
            db.ChangeTracker.Clear();
            var saved=await service.Load(masterId,false,token);
            return Ok(await service.Snapshot(saved!,token));
        }catch(InboundValidationException error){await transaction.RollbackAsync(token);return BadRequest(new ProblemDetails{Title=error.Message});}
        catch(DbUpdateException){await transaction.RollbackAsync(token);return Conflict(new ProblemDetails{Title="PLUS rejected a conflicting or linked shipment change. Reload the shipment before retrying."});}
    }

    private void Sync<T>(List<T> existing,List<InboundRow> rows,InboundField[] fields,OceanInboundDocuments service,Action<T> parent) where T:class,new()=>
        Sync(existing,rows,fields,service,(entity,_)=>parent(entity));
    private void Sync<T>(List<T> existing,List<InboundRow> rows,InboundField[] fields,OceanInboundDocuments service,Action<T,InboundRow> parent) where T:class,new()
    {
        int Id(T entity)=>(int)typeof(T).GetProperty("FId")!.GetValue(entity)!;
        foreach(var row in rows){
            var entity=row.Id>0?existing.Single(entity=>Id(entity)==row.Id):OceanInboundDocuments.New<T>();
            service.Apply(entity,row,fields);parent(entity,row);if(row.Id==0)db.Set<T>().Add(entity);
        }
        db.Set<T>().RemoveRange(existing.Where(entity=>!rows.Any(row=>row.Id==Id(entity))));
    }
    private async Task<string> AllocateReference(string branchCode,CancellationToken token)
    {
        var branch=await db.TCodebranches.FromSqlInterpolated($"SELECT * FROM [dbo].[T_CODEBRANCH] WITH (UPDLOCK, HOLDLOCK) WHERE [F_Branch] = {branchCode}").SingleOrDefaultAsync(token);
        string Next(string value){
            if(!long.TryParse(value.Trim(),NumberStyles.None,CultureInfo.InvariantCulture,out var counter)||counter<0||counter>=int.MaxValue)
                throw new InboundValidationException("The PLUS ocean import reference counter needs administrator review.");
            return (counter+1).ToString(CultureInfo.InvariantCulture).PadLeft(value.Trim().Length,'0');
        }
        if(branch is not null&&!string.IsNullOrWhiteSpace(branch.FOirefNo)){
            branch.FOirefNo=Next(branch.FOirefNo);return branch.FOirefPrefix+branch.FOirefNo;
        }
        var company=await db.TCodedata.FromSqlRaw("SELECT TOP (1) * FROM [dbo].[T_CODEDATA] WITH (UPDLOCK, HOLDLOCK) ORDER BY [F_ID]").SingleOrDefaultAsync(token);
        if(company is null)throw new InboundValidationException("PLUS company reference numbering is not configured.");
        company.FOirefNo=Next(company.FOirefNo);return company.FOirefPrefix+company.FOirefNo;
    }
}
