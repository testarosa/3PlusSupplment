using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PlusWebApi.Data;
using PlusWebApi.Services;

namespace PlusWebApi.Controllers;
[ApiController]
[ResponseCache(NoStore=true,Location=ResponseCacheLocation.None)]
[Route("api/ocean-inbound/location-mappings")]
public sealed class OceanLocationMappingsController(PlusDbContext db,IConfiguration configuration):ControllerBase
{
    public sealed record SaveRequest(string LocationType,string SourceName,int PlusPortId,int? ExpectedVersion);
    private OceanLocationMappings Store()=>new(configuration.GetConnectionString("SupplementDatabase")??throw new InvalidOperationException("Supplement mapping storage is not configured."));
    [HttpGet]
    public async Task<IActionResult> Resolve([FromQuery]string locationType,[FromQuery]string sourceName,CancellationToken token) {
        try {
            OceanLocationMappings.Validate(locationType,sourceName);
            var mapping=await Store().Find(locationType,sourceName,token);
            var saved=mapping is null?null:await db.TCodeoceanports.AsNoTracking().Where(p=>p.FId==mapping.PlusPortId).Select(p=>new{id=p.FId,code=p.FCode,name=p.FPortName}).SingleOrDefaultAsync(token);
            // Exact equality only. Prefix/alias suggestions require an explicit operator choice.
            var candidates=await db.TCodeoceanports.AsNoTracking().Where(p=>p.FCode==sourceName||p.FPortName==sourceName).OrderBy(p=>p.FPortName).ThenBy(p=>p.FCode).Take(3).Select(p=>new{id=p.FId,code=p.FCode,name=p.FPortName}).ToListAsync(token);
            var match=saved??(candidates.Count==1?candidates[0]:null);
            if(match is null&&candidates.Count==0){
                var city=sourceName.Split(',')[0].Trim();
                if(city.StartsWith("PUSAN",StringComparison.OrdinalIgnoreCase))city="BUSAN";
                candidates=await db.TCodeoceanports.AsNoTracking().Where(p=>p.FPortName.StartsWith(city)||p.FCode.StartsWith(city)).OrderBy(p=>p.FPortName).ThenBy(p=>p.FCode).Take(15).Select(p=>new{id=p.FId,code=p.FCode,name=p.FPortName}).ToListAsync(token);
            }
            return Ok(new{mapping,match,candidates,matchKind=saved is not null?"saved":match is not null?"exact":mapping is not null?"stale":"unresolved"});
        }catch(InboundValidationException error){return BadRequest(new ProblemDetails{Title=error.Message});}
    }
    [HttpPost]
    public async Task<IActionResult> Save(SaveRequest request,CancellationToken token) {
        var key=configuration["AccountsPayable:PortalWriteKey"];
        if(string.IsNullOrWhiteSpace(key))return Problem(title:"Location mapping is not configured.",statusCode:503);
        if(!CryptographicOperations.FixedTimeEquals(Encoding.UTF8.GetBytes(key),Encoding.UTF8.GetBytes(Request.Headers["X-AP-Write-Key"].ToString())))return StatusCode(403);
        var actor=Request.Headers["X-AP-Operator"].ToString();
        if(string.IsNullOrWhiteSpace(actor)||actor.Length>10||actor.Any(char.IsControl)||!await db.TUsers.AnyAsync(u=>u.FUserId==actor,token))return BadRequest(new ProblemDetails{Title="A valid signed-in PLUS operator is required."});
        try {
            OceanLocationMappings.Validate(request.LocationType,request.SourceName);
            var port=await db.TCodeoceanports.AsNoTracking().SingleOrDefaultAsync(p=>p.FId==request.PlusPortId,token);
            if(port is null)return BadRequest(new ProblemDetails{Title="This location no longer exists in PLUS. Search and select it again."});
            var mapping=await Store().Save(request.LocationType,request.SourceName,port.FId,port.FCode,port.FPortName,request.ExpectedVersion,actor,token);
            return Ok(new{mapping,match=new{id=port.FId,code=port.FCode,name=port.FPortName},matchKind="saved"});
        }catch(InboundValidationException error){return BadRequest(new ProblemDetails{Title=error.Message});}
        catch(OceanLocationMappingConflictException){return Conflict(new ProblemDetails{Title="Another operator changed this mapping. Reload the location match before confirming a replacement."});}
    }
}
