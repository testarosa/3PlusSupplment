using System.Text.Json;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using PlusWebApi.Controllers;
using PlusWebApi.Data;
using PlusWebApi.Services;
var passed=0;void Check(bool ok,string text){if(!ok)throw new Exception(text);passed++;}
Check(OceanCompanyMappings.Normalize("RAMSES CO., LTD.")==OceanCompanyMappings.Normalize("ramses co ltd"),"Punctuation and case normalize consistently");
Check(OceanCompanyMappings.Normalize("서울 물류")!=OceanCompanyMappings.Normalize("부산 물류"),"Non-Latin names remain distinct");
Check(OceanCompanyMappings.ValidType("agent")&&OceanCompanyMappings.ValidType("carrier")&&!OceanCompanyMappings.ValidType("loading"),"Company roles cannot become port mappings");
using var db=new PlusDbContext(new DbContextOptionsBuilder<PlusDbContext>().UseSqlServer("Server=localhost;Database=Unused;Integrated Security=true;TrustServerCertificate=true").Options);
var cfg=new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string,string?>{{"AccountsPayable:PortalWriteKey","test-key"}}).Build();
var controller=new OceanCompanyMappingsController(db,cfg){ControllerContext=new(){HttpContext=new DefaultHttpContext()}};
Check(await controller.Save(new("agent","TEST",1,null),default) is StatusCodeResult status&&status.StatusCode==403,"Direct mapping writes require the portal key");
Check(await controller.Resolve("loading","TEST",default) is BadRequestObjectResult,"Invalid roles fail before querying databases");
if(args.Contains("--sql")){
 using var config=JsonDocument.Parse(File.ReadAllText(@"\\192.168.20.8\c$\ProgramData\3PlusAccountsPayable\settings.json"));
 var connection=config.RootElement.GetProperty("ConnectionStrings").GetProperty("SupplementDatabase").GetString()!;
 await using var sql=new SqlConnection(OceanCompanyMappings.Connection(connection));await sql.OpenAsync();await using var tx=(SqlTransaction)await sql.BeginTransactionAsync(System.Data.IsolationLevel.Serializable);
 var source="__CODEX_COMPANY_"+Guid.NewGuid().ToString("N");
 var agent=await OceanCompanyMappings.Save(sql,tx,"agent",source,100,"TEST FULL","TEST",null,"TEST",default);
 var repeated=await OceanCompanyMappings.Save(sql,tx,"agent",source.ToLowerInvariant(),100,"TEST FULL","TEST",null,"TEST",default);
 Check(agent.Id==repeated.Id&&repeated.Version==1,"Repeat confirmations deduplicate");
 var carrier=await OceanCompanyMappings.Save(sql,tx,"carrier",source,200,"CARRIER FULL","CARRIER",null,"TEST",default);
 Check(agent.Id!=carrier.Id,"Agent and carrier mappings remain separate");
 try{await OceanCompanyMappings.Save(sql,tx,"agent",source,300,"THIRD","THIRD",null,"TEST",default);throw new Exception("Expected conflict");}catch(OceanCompanyMappingConflictException){passed++;}
 var updated=await OceanCompanyMappings.Save(sql,tx,"agent",source,300,"THIRD","THIRD",agent.Version,"TEST",default);Check(updated.Version==2&&updated.PlusCompanyId==300,"Explicit replacements increment version");
 try{await OceanCompanyMappings.Save(sql,tx,"agent",source,400,"FOURTH","FOURTH",agent.Version,"TEST",default);throw new Exception("Expected conflict");}catch(OceanCompanyMappingConflictException){passed++;}
 var customer=await OceanCompanyMappings.Save(sql,tx,"customer",source,300,"CUSTOMER","CUSTOMER",null,"TEST",default);Check(customer.Id!=agent.Id&&customer.Id!=carrier.Id,"House party aliases remain separate from master roles");
 await tx.RollbackAsync();await using var count=new SqlCommand("SELECT COUNT(*) FROM dbo.OceanCompanyMapping WHERE SourceName=@source",sql);count.Parameters.AddWithValue("@source",source);Check(Convert.ToInt32(await count.ExecuteScalarAsync())==0,"All integration test mappings rolled back");
}
Console.WriteLine($"Company mapping checks: {passed} passed.");
