using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using PlusSupplement.Models;
using DocProcessApi.Controllers.Rates;
using C=DocProcessApi.Controllers.Rates.RateManagementController;

if(args.Length>0&&args[0]=="backfill"){
 var configuration=JsonDocument.Parse(File.ReadAllText(args[1]));var connectionString=configuration.RootElement.GetProperty("ConnectionStrings").GetProperty("DefaultConnection1").GetString()!;
 await using var connection=new SqlConnection(connectionString);await connection.OpenAsync();await using(var guard=new SqlCommand("SELECT DB_NAME()",connection)){if(!string.Equals((string?)await guard.ExecuteScalarAsync(),"PlusSupplment",StringComparison.OrdinalIgnoreCase))throw new Exception("Backfill only supports PlusSupplment");}
 var ids=new List<int>();await using(var command=new SqlCommand("SELECT Id FROM dbo.RateCard WHERE MatchKey IS NULL",connection)){await using var reader=await command.ExecuteReaderAsync();while(await reader.ReadAsync())ids.Add(reader.GetInt32(0));}
 var count=0;foreach(var id in ids){await using var db=new PlusSupplmentContext(new DbContextOptionsBuilder<PlusSupplmentContext>().UseSqlServer(connectionString).Options);var controller=new C(db,new ConfigurationBuilder().Build());var action=(ObjectResult)await controller.Get(id,default);var snapshot=(JsonElement)action.Value!;var card=JsonSerializer.Deserialize<C.Card>(snapshot.GetRawText(),new JsonSerializerOptions{PropertyNameCaseInsensitive=true})!;await using var update=new SqlCommand("UPDATE dbo.RateCard SET MatchKey=@key WHERE Id=@id AND Revision=@revision AND MatchKey IS NULL",connection);update.Parameters.AddWithValue("@key",C.RateMatchKey(card));update.Parameters.AddWithValue("@id",id);update.Parameters.AddWithValue("@revision",card.Revision);count+=await update.ExecuteNonQueryAsync();}
 Console.WriteLine($"Backfilled {count} rate match keys; business revisions and amounts unchanged.");return;
}
var options=new JsonSerializerOptions{PropertyNameCaseInsensitive=true};
var sample=new C.Card{Customer="Customer",Destination="Ontario, CA",Via="LGB",Equipment="20'",Currency="USD",EffectiveFrom=new(2026,11,1),EffectiveTo=new(2026,11,14),Notes="Carrier agreement",SourceFile="Original.xlsx",SourceSheet="November",SourceKey=new string('a',64),Charges=[new(){Description="Freight",Category="Ocean",BillingUnit="Per Container",ValueKind="Fixed",Amount=100,SourceValue="100",SourceCell="D5"}]};
T Copy<T>(T value)=>JsonSerializer.Deserialize<T>(JsonSerializer.Serialize(value),options)!;
void Check(bool value,string label){if(!value)throw new Exception(label);Console.WriteLine("PASS "+label);}
var renamed=Copy(sample);renamed.SourceFile="Renamed.xlsx";renamed.SourceKey=new string('b',64);renamed.Charges[0].SourceCell="F9";
Check(C.RateMatchKey(sample)==C.RateMatchKey(renamed)&&C.RateContentKey(sample)==C.RateContentKey(renamed),"Filename and source coordinates do not create new identities");
renamed.Charges[0].Amount=200;Check(C.RateContentKey(sample)!=C.RateContentKey(renamed),"Changed amount is identified for review");
if(args.Length==0)return;
var config=JsonDocument.Parse(File.ReadAllText(args[0]));var original=config.RootElement.GetProperty("ConnectionStrings").GetProperty("DefaultConnection1").GetString()!;
var sourceBuilder=new SqlConnectionStringBuilder(original);var sourceDb=sourceBuilder.InitialCatalog.Replace("]","]]");var masterBuilder=new SqlConnectionStringBuilder(original){InitialCatalog="master"};
var testDb="RateWorkflowTests_"+Guid.NewGuid().ToString("N");var created=false;
await using var master=new SqlConnection(masterBuilder.ConnectionString);await master.OpenAsync();
async Task Exec(SqlConnection c,string sql){await using var cmd=new SqlCommand(sql,c);cmd.CommandTimeout=90;await cmd.ExecuteNonQueryAsync();}
var testBuilder=new SqlConnectionStringBuilder(original){InitialCatalog=testDb};
async Task<JsonElement> Call(Func<C,Task<IActionResult>> action,int expected=200){await using var db=new PlusSupplmentContext(new DbContextOptionsBuilder<PlusSupplmentContext>().UseSqlServer(testBuilder.ConnectionString).Options);await db.Database.OpenConnectionAsync();await using(var guard=db.Database.GetDbConnection().CreateCommand()){guard.CommandText="SELECT DB_NAME()";if((string?)await guard.ExecuteScalarAsync()!=testDb)throw new Exception("Test context escaped isolated database");}var cfg=new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string,string?>{{"RateManagement:WriteKey","test-key"}}).Build();var controller=new C(db,cfg){ControllerContext=new(){HttpContext=new DefaultHttpContext()}};controller.Request.Headers["X-Rate-Write-Key"]="test-key";controller.Request.Headers["X-Rate-Operator"]="TestOperator";var result=await action(controller);var code=result is ObjectResult o?o.StatusCode??200:result is StatusCodeResult st?st.StatusCode:200;if(expected!=0&&code!=expected)throw new Exception($"Expected {expected}, got {code}: {JsonSerializer.Serialize((result as ObjectResult)?.Value)}");return JsonSerializer.SerializeToElement((result as ObjectResult)?.Value);}
try{
 await Exec(master,$"CREATE DATABASE [{testDb}]");created=true;
 await Exec(master,$"SELECT TOP 0 * INTO [{testDb}].dbo.CrdrHeaderTemplate FROM [{sourceDb}].dbo.CrdrHeaderTemplate;SELECT TOP 0 * INTO [{testDb}].dbo.CrdrDetailTemplate FROM [{sourceDb}].dbo.CrdrDetailTemplate;");
 await using(var sql=new SqlConnection(testBuilder.ConnectionString)){await sql.OpenAsync();foreach(var path in args.Skip(1)){var schema=File.ReadAllText(path).Replace("N'PlusSupplment'","N'"+testDb+"'");await Exec(sql,schema);}}
 var a=Copy(sample);a.ImportAction="InsertIfNew";var saved=await Call(c=>c.Save(a,default));var id=saved.GetProperty("id").GetInt32();var revision=saved.GetProperty("revision").GetInt32();
 var matches=await Call(c=>c.Match(Copy(renamed),default));Check(matches.GetArrayLength()==1&&!matches[0].GetProperty("unchanged").GetBoolean(),"Renamed changed workbook matches existing rate");
 var checkInsert=Copy(sample);checkInsert.ImportAction="InsertIfNew";await Call(c=>c.Save(checkInsert,default),409);
 var changed=Copy(renamed);changed.Id=id;changed.Revision=revision;changed.ImportAction="Update";var updated=await Call(c=>c.Save(Copy(changed),default));revision=updated.GetProperty("revision").GetInt32();
 await Call(c=>c.Save(Copy(changed),default),409);Check(true,"Concurrent stale import update rejected");
 var separate=Copy(renamed);separate.ImportAction="InsertNew";var separateSaved=await Call(c=>c.Save(separate,default));Check(separateSaved.GetProperty("id").GetInt32()!=id,"Explicit separate import keeps both cards");
 var template=new C.LinkedTemplate{Name="Linked test template",Agent=42,AgentName="Test Agent",Term=30,FreightType="OI",Details=[new(){Description="Freight",Credit=200,PerContainer=true},new(){Description="Profit share",IsProfitShareDestination=true}]};
 var request=new C.TemplateSave(Guid.NewGuid(),id,revision,null,template);var retry=Copy(request);
 var result=await Call(c=>c.SaveTemplate(request,default));var templateId=result.GetProperty("headerId").GetInt32();var replay=await Call(c=>c.SaveTemplate(retry,default));Check(replay.GetProperty("headerId").GetInt32()==templateId,"Retry returns original save without duplicate template");
 var snapshot=await Call(c=>c.Snapshot(templateId,default));var oldVersion=snapshot.GetProperty("version").GetString();Check(snapshot.GetProperty("template").GetProperty("details")[1].GetProperty("isProfitShareDestination").GetBoolean(),"Designated profit-share row saved by rate transfer and included in versioned snapshot");
 await using(var sql=new SqlConnection(testBuilder.ConnectionString)){await sql.OpenAsync();await Exec(sql,$"UPDATE dbo.CrdrHeaderTemplate SET Term=45 WHERE Id={templateId}");}
 var replacement=Copy(template);replacement.HeaderId=templateId;replacement.UserName="FORGED_OWNER";replacement.Details[0].Credit=300;
 await Call(c=>c.SaveTemplate(new(Guid.NewGuid(),id,revision,oldVersion,replacement),default),409);Check(true,"Replacement rejects a template changed by another editor");
 snapshot=await Call(c=>c.Snapshot(templateId,default));var freshVersion=snapshot.GetProperty("version").GetString();
 var replaceResult=await Call(c=>c.SaveTemplate(new(Guid.NewGuid(),id,revision,freshVersion,replacement),default));
 var after=await Call(c=>c.Snapshot(templateId,default));Check(after.GetProperty("template").GetProperty("userName").GetString()=="TestOperator","Replacement preserves original template operator");
 var links=await Call(c=>c.Links(id,default));Check(links.GetArrayLength()==1&&!links[0].GetProperty("templateChanged").GetBoolean(),"Rate/template link stored atomically with current version");
 var rate=JsonSerializer.Deserialize<C.Card>(updated.GetRawText(),options)!;rate.Notes="New agreement";var newRate=await Call(c=>c.Save(rate,default));
 await Call(c=>c.SaveTemplate(new(Guid.NewGuid(),id,revision,replaceResult.GetProperty("version").GetString(),replacement),default),409);Check(true,"Changed source rate blocks stale template application");
 links=await Call(c=>c.Links(id,default));Check(links[0].GetProperty("rateChanged").GetBoolean(),"Source rate changes flagged on linked template");
 await using(var sql=new SqlConnection(testBuilder.ConnectionString)){await sql.OpenAsync();await using var cmd=new SqlCommand("SELECT COUNT(*) FROM dbo.RateTemplateAudit WHERE BeforeSnapshot IS NOT NULL",sql);Check(Convert.ToInt32(await cmd.ExecuteScalarAsync())==1,"Previous template snapshot retained for replacement");}
 var editorSnapshot=await Call(c=>c.Snapshot(templateId,default));
 var editRequest=new DataModel.Dtos.CrdrTemplate.UpdateCrdrTemplateDto{HeaderId=templateId,ExpectedVersion=editorSnapshot.GetProperty("version").GetString(),UserName="TestOperator",Agent=42,AgentName="Test Agent",FreightType="OI",Term=60,Details=[new(){Description="Manually edited",Debit=400,PerContainer=true},new(){Description="Commission",IsProfitShareDestination=true}]};
 async Task StandardEdit(DataModel.Dtos.CrdrTemplate.UpdateCrdrTemplateDto dto){await using var context=new PlusSupplmentContext(new DbContextOptionsBuilder<PlusSupplmentContext>().UseSqlServer(testBuilder.ConnectionString).Options);var helper=new DocProcessApi.Helper.DB.DBHelperCrdrTemplate(context);if(await helper.UpdateCrdrTemplate(dto) is null)throw new Exception("Standard editor failed");}
 await StandardEdit(editRequest);var destinationSnapshot=await Call(c=>c.Snapshot(templateId,default));Check(destinationSnapshot.GetProperty("template").GetProperty("details")[1].GetProperty("isProfitShareDestination").GetBoolean(),"Standard template editor preserves the destination row");var rejected=false;try{await StandardEdit(editRequest);}catch(DbUpdateConcurrencyException){rejected=true;}Check(rejected,"Standard editor rejects stale changes after another template save");
 var concurrentA=Copy(sample);concurrentA.Customer="Concurrent customer";concurrentA.SourceKey=null;concurrentA.ImportAction="InsertIfNew";var concurrentB=Copy(concurrentA);
 var attempts=await Task.WhenAll(Call(c=>c.Save(concurrentA,default),0),Call(c=>c.Save(concurrentB,default),0));
 Check(attempts.Count(a=>a.TryGetProperty("id",out _))==1,"Simultaneous repeat imports create only one rate");
 var versionBeforeFailure=(await Call(c=>c.Snapshot(templateId,default))).GetProperty("version").GetString();
 await using(var sql=new SqlConnection(testBuilder.ConnectionString)){await sql.OpenAsync();await Exec(sql,"CREATE TRIGGER RateWorkflowAuditFailure ON dbo.RateTemplateAudit FOR INSERT AS BEGIN RAISERROR ('Forced test audit failure',16,1); ROLLBACK TRANSACTION; END");}
 var failed=false;try{var failTemplate=Copy(replacement);failTemplate.Details[0].Credit=999;await Call(c=>c.SaveTemplate(new(Guid.NewGuid(),id,newRate.GetProperty("revision").GetInt32(),versionBeforeFailure,failTemplate),default));}catch(Exception){failed=true;}
 Check(failed,"Forced audit failure rejected save");
 var afterFailure=await Call(c=>c.Snapshot(templateId,default));Check(afterFailure.GetProperty("version").GetString()==versionBeforeFailure,"Template and charge replacement rolled back when audit failed");
 Console.WriteLine("Isolated SQL workflow tests completed; no live rate or template records were changed.");
}finally{SqlConnection.ClearAllPools();if(created){if(!System.Text.RegularExpressions.Regex.IsMatch(testDb,"^RateWorkflowTests_[a-f0-9]{32}$"))throw new Exception("Unsafe test database name");await Exec(master,$"ALTER DATABASE [{testDb}] SET SINGLE_USER WITH ROLLBACK IMMEDIATE; DROP DATABASE [{testDb}]");Console.WriteLine("Disposed isolated test database.");}}
