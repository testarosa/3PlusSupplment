using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PlusWebApi.Data;
using PlusWebApi.Services;

namespace PlusWebApi.Controllers;
[ApiController]
[ResponseCache(NoStore=true,Location=ResponseCacheLocation.None)]
[Route("api/ocean-inbound/company-mappings")]
public sealed class OceanCompanyMappingsController(PlusDbContext db,IConfiguration configuration):ControllerBase
{
    public sealed record SaveRequest(string CompanyType,string SourceName,int PlusCompanyId,int? ExpectedVersion);
    private OceanCompanyMappings Store()=>new(configuration.GetConnectionString("SupplementDatabase")??throw new InvalidOperationException("Supplement mapping storage is not configured."));
    [HttpGet]
    public async Task<IActionResult> Resolve([FromQuery]string companyType,[FromQuery]string sourceName,CancellationToken token) {
        try {
            OceanCompanyMappings.Validate(companyType,sourceName);
            var mapping=await Store().Find(companyType,sourceName,token);
            var saved=mapping is null?null:await db.TCompanies.AsNoTracking().Where(c=>c.FId==mapping.PlusCompanyId).Select(c=>new{id=c.FId,name=c.FSname,fullName=c.FFname,bondNumber=c.FBondNo}).SingleOrDefaultAsync(token);
            var candidates=await db.TCompanies.AsNoTracking().Where(c=>c.FSname==sourceName||c.FFname==sourceName).OrderBy(c=>c.FSname).ThenBy(c=>c.FId).Take(3).Select(c=>new{id=c.FId,name=c.FSname,fullName=c.FFname,bondNumber=c.FBondNo}).ToListAsync(token);
            var match=saved??(candidates.Count==1?candidates[0]:null);
            if(match is null&&candidates.Count==0){
                var prefix=sourceName.Trim().Split(' ',StringSplitOptions.RemoveEmptyEntries)[0];
                candidates=await db.TCompanies.AsNoTracking().Where(c=>c.FSname.StartsWith(prefix)||c.FFname.StartsWith(prefix)).OrderBy(c=>c.FSname).ThenBy(c=>c.FId).Take(15).Select(c=>new{id=c.FId,name=c.FSname,fullName=c.FFname,bondNumber=c.FBondNo}).ToListAsync(token);
            }
            var matchKind=saved is not null?"saved":match is not null?"exact":mapping is not null?"stale":"unresolved";
            if(companyType=="notify"){
                var ids=candidates.Select(c=>c.id).ToList();
                if(saved is not null)ids.Add(saved.id);
                var contacts=await OceanInboundWorkspaceController.CompanyContacts(db,db.TCompanies.AsNoTracking().Where(c=>ids.Contains(c.FId)),token);
                return Ok(new{mapping,match=contacts.FirstOrDefault(c=>c.Id==match?.id),candidates=contacts,matchKind});
            }
            return Ok(new{mapping,match,candidates,matchKind});
        }catch(InboundValidationException error){return BadRequest(new ProblemDetails{Title=error.Message});}
    }
    [HttpPost]
    public async Task<IActionResult> Save(SaveRequest request,CancellationToken token) {
        var key=configuration["AccountsPayable:PortalWriteKey"];
        if(string.IsNullOrWhiteSpace(key))return Problem(title:"Company mapping is not configured.",statusCode:503);
        if(!CryptographicOperations.FixedTimeEquals(Encoding.UTF8.GetBytes(key),Encoding.UTF8.GetBytes(Request.Headers["X-AP-Write-Key"].ToString())))return StatusCode(403);
        var actor=Request.Headers["X-AP-Operator"].ToString();
        if(string.IsNullOrWhiteSpace(actor)||actor.Length>10||actor.Any(char.IsControl)||!await db.TUsers.AnyAsync(u=>u.FUserId==actor,token))return BadRequest(new ProblemDetails{Title="A valid signed-in PLUS operator is required."});
        try {
            OceanCompanyMappings.Validate(request.CompanyType,request.SourceName);
            var company=await db.TCompanies.AsNoTracking().SingleOrDefaultAsync(c=>c.FId==request.PlusCompanyId,token);
            if(company is null)return BadRequest(new ProblemDetails{Title="This company no longer exists in PLUS. Search and select it again."});
            var mapping=await Store().Save(request.CompanyType,request.SourceName,company.FId,company.FFname,company.FSname,request.ExpectedVersion,actor,token);
            return Ok(new{mapping,match=new{id=company.FId,name=company.FSname,fullName=company.FFname,bondNumber=company.FBondNo},matchKind="saved"});
        }catch(InboundValidationException error){return BadRequest(new ProblemDetails{Title=error.Message});}
        catch(OceanCompanyMappingConflictException){return Conflict(new ProblemDetails{Title="Another operator changed this mapping. Reload the company match before confirming a replacement."});}
    }
}
