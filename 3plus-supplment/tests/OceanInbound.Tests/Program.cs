using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using PlusWebApi.Contracts.OceanInbound;
using PlusWebApi.Data;
using PlusWebApi.Models;
using PlusWebApi.Services;

using var db=new PlusDbContext(new DbContextOptionsBuilder<PlusDbContext>().UseSqlServer("Server=localhost;Database=Unused;Integrated Security=true;TrustServerCertificate=true",sql=>sql.UseCompatibilityLevel(100)).Options);
var service=new OceanInboundDocuments(db);var passed=0;
void Check(bool condition,string message){if(!condition)throw new Exception(message);passed++;}
void Reject(Action action,string message){try{action();throw new Exception("Expected rejection: "+message);}catch(InboundValidationException){passed++;}}
JsonElement J(object? value)=>JsonSerializer.SerializeToElement(value);
InboundRow Row(int id,string key,params (string,object?)[] fields)=>new(){Id=id,Key=key,Fields=fields.ToDictionary(pair=>pair.Item1,pair=>J(pair.Item2))};
InboundGraph Graph()=>new(){Master=new(){FId=10},Houses=[new(){FId=30,FOimblid=10},new(){FId=31,FOimblid=10}],Containers=[new(){FId=20,FOimblid=10}],Allocations=[new(){FId=40,FOihblid=30,FOimcntId=20}],HouseCharges=[new(){FId=50,FOihblid=30}]};
InboundDocument Document()=>new(){Master=Row(10,"m10",("fMblno","MASTER"),("fAgent",12)),Containers=[Row(20,"c20",("fContainerNo","CONT1"))],Houses=[new(){Id=30,Key="h30",Fields=new(){["fHblno"]=J("H1")},Containers=[new(){Id=40,Key="a40",ContainerKey="c20"}],Charges=[Row(50,"hc50")]},new(){Id=31,Key="h31",Fields=new(){["fHblno"]=J("H2")},Containers=[new(){Key="new-allocation",ContainerKey="c20"}]}]};

foreach(var table in OceanInboundSchema.Tables.Values)foreach(var field in table.Fields){
 Check(table.Type.GetProperty(field.Property) is not null,$"Unknown model property {field.Property}");
 Check(db.Model.FindEntityType(table.Type)?.FindProperty(field.Property) is not null,$"Unmapped property {field.Property}");
 if(field.Companion is not null)Check(table.Type.GetProperty(field.Companion) is not null,"Missing party-name companion");
}
OceanInboundDocuments.ValidateShape(Document(),Graph());passed++;
var invalid=Document();invalid.Houses[0].Id=999;Reject(()=>OceanInboundDocuments.ValidateShape(invalid,Graph()),"House from another MBL");
invalid=Document();invalid.Houses[1].Charges=[Row(50,"foreign-charge")];Reject(()=>OceanInboundDocuments.ValidateShape(invalid,Graph()),"House charge from another HBL");
invalid=Document();invalid.Houses[0].Containers[0].ContainerKey="outside";Reject(()=>OceanInboundDocuments.ValidateShape(invalid,Graph()),"Container outside MBL");
invalid=Document();invalid.Houses[0].Goods=[new(){Key="new-goods",ContainerKey="outside"}];Reject(()=>OceanInboundDocuments.ValidateShape(invalid,Graph()),"Goods outside MBL");
invalid=Document();invalid.Houses.RemoveAt(1);Reject(()=>OceanInboundDocuments.ValidateShape(invalid,Graph()),"Implicit deletion of existing HBL");
invalid=Document();invalid.Containers[0].Id=999;Reject(()=>OceanInboundDocuments.ValidateShape(invalid,Graph()),"Container owned by another MBL");
invalid=Document();invalid.Houses[0].Containers.Add(new(){Key="duplicate",ContainerKey="c20"});Reject(()=>OceanInboundDocuments.ValidateShape(invalid,Graph()),"Duplicate allocation on one HBL");
invalid=Document();invalid.Houses[1].Fields["fHblno"]=J(" h1 ");Reject(()=>OceanInboundDocuments.ValidateShape(invalid,Graph()),"Duplicate HBL number");
var master=OceanInboundDocuments.New<TOimmain>();master.FBranch="LA";master.FRefNo="OI100";
service.Apply(master,Row(10,"m",("fMblno","WHLC120GA09970"),("fAgent",12),("fBranch","ATL"),("fRefNo","SPOOF")),OceanInboundSchema.Master);
Check(master.FBranch=="LA"&&master.FRefNo=="OI100","Readonly branch/reference spoofing");
Check(master.FMblno=="WHLC120GA09970","Master bill assignment");
Reject(()=>service.Apply(master,Row(10,"m",("fU1id","SPOOF")),OceanInboundSchema.Master),"Audit field injection");
Reject(()=>service.Apply(master,Row(10,"m",("fMblno",new string('x',100))),OceanInboundSchema.Master),"Database length limit");
Reject(()=>service.Apply(master,Row(10,"m",("fEta","2026-02-30")),OceanInboundSchema.Master),"Invalid calendar date");
Reject(()=>service.Apply(master,Row(10,"m",("fEta","2099-01-01")),OceanInboundSchema.Master),"SQL date range");
Reject(()=>service.Apply(master,Row(10,"m",("fProfitShare",101)),OceanInboundSchema.Master),"Invalid profit-share percentage");
Reject(()=>service.Apply(OceanInboundDocuments.New<TOimcontainer>(),Row(0,"c",("fContainerNo","C1"),("fPkgs",1.5)),OceanInboundSchema.Container),"Integer package field");
Reject(()=>service.Apply(OceanInboundDocuments.New<TOihacct>(),Row(0,"charge",("fPreCost",1.001)),OceanInboundSchema.HouseCharge),"Charge amount precision");
var goods=OceanInboundDocuments.New<TOihpono>();service.Apply(goods,Row(0,"g",("fDescription","Garments"),("fUprice",1.2345)),OceanInboundSchema.Goods);Check(goods.FUprice==1.2345,"Goods unit price precision");
var existingBlankGoods=OceanInboundDocuments.New<TOihpono>();
service.Apply(existingBlankGoods,Row(40,"g40",("fDescription","")),OceanInboundSchema.Goods);
Check(existingBlankGoods.FDescription=="","Existing generated goods rows can keep their blank description when the shipment is edited");
Reject(()=>service.Apply(OceanInboundDocuments.New<TOihpono>(),Row(0,"new-goods",("fDescription","")),OceanInboundSchema.Goods),"An operator-created goods row requires a description");
Reject(()=>service.Apply(goods,Row(41,"g41",("fDescription","")),OceanInboundSchema.Goods),"An existing goods description cannot be cleared");
var house=OceanInboundDocuments.New<TOihmain>();service.Apply(house,Row(0,"h",("fHblno","H1"),("fImemo","Line one\nLine two")),OceanInboundSchema.House);Check(house.FImemo=="Line one\nLine two","Multiline memo retention");
Check(house.Rowguid!=Guid.Empty&&house.FShipmentid is not null,"Initialize legacy strings and replication GUID");
var graph=Graph();var revision=OceanInboundDocuments.Revision(graph);graph.Master.FU2date=DateTime.Now;Check(OceanInboundDocuments.Revision(graph)!=revision,"External audit change must invalidate revision");
var schemaJson=JsonSerializer.Serialize(service.Schema(),new JsonSerializerOptions(JsonSerializerDefaults.Web));
if(args.Length==2&&args[0]=="--schema-out")File.WriteAllText(args[1],schemaJson);

TOimmain ScheduleMaster(int id)=>new(){FId=id,FVessel="EVER GIVEN",FEta=new DateTime(2026,12,10),FFeta=new DateTime(2026,12,12),FU2id="OLD",FU2date=new DateTime(2026,12,1),FFileClosed="",FMblno="KEEP"};
InboundScheduleRequest ScheduleRequest(List<TOimmain> masters,string eta="2026-12-15",string finalEta="2026-12-17")=>new("EVER GIVEN",eta,finalEta,masters.Select(master=>new InboundScheduleRow(master.FId,OceanInboundScheduleUpdates.Revision(master))).ToList());
void ScheduleConflict(Action action,string message){try{action();throw new Exception("Expected schedule conflict: "+message);}catch(InboundScheduleConflictException){passed++;}}
var scheduled=new List<TOimmain>{ScheduleMaster(1),ScheduleMaster(2)};
var scheduleRequest=ScheduleRequest(scheduled);var auditNow=new DateTime(2026,12,6,15,0,0);
OceanInboundScheduleUpdates.Apply(scheduleRequest,scheduled,"OPERATOR",auditNow);
Check(scheduled.All(master=>master.FEta==new DateTime(2026,12,15)&&master.FFeta==new DateTime(2026,12,17)),"Update both dates for every selected master");
Check(scheduled.All(master=>master.FU2id=="OPERATOR"&&master.FU2date==auditNow&&master.FMblno=="KEEP"&&master.FVessel=="EVER GIVEN"),"Audit date edits without altering other master fields");
ScheduleConflict(()=>OceanInboundScheduleUpdates.Apply(scheduleRequest,scheduled,"OPERATOR",auditNow),"Old revision cannot be replayed after a date update");
scheduled=[ScheduleMaster(1),ScheduleMaster(2)];scheduleRequest=ScheduleRequest(scheduled);scheduled[1].FU2date=auditNow;
ScheduleConflict(()=>OceanInboundScheduleUpdates.Apply(scheduleRequest,scheduled,"OPERATOR",auditNow),"Concurrent PLUS edits");
Check(scheduled[0].FEta==new DateTime(2026,12,10),"A conflict on the second row leaves the first unchanged");
scheduled=[ScheduleMaster(1),ScheduleMaster(2)];scheduled[1].FVessel="OTHER VESSEL";scheduleRequest=ScheduleRequest(scheduled);
ScheduleConflict(()=>OceanInboundScheduleUpdates.Apply(scheduleRequest,scheduled,"OPERATOR",auditNow),"Mixed vessels");
Check(scheduled.All(master=>master.FEta==new DateTime(2026,12,10)),"Mixed vessel rejection cannot partially edit dates");
scheduled=[ScheduleMaster(1),ScheduleMaster(2)];scheduled[1].FFileClosed="Y";scheduleRequest=ScheduleRequest(scheduled);
ScheduleConflict(()=>OceanInboundScheduleUpdates.Apply(scheduleRequest,scheduled,"OPERATOR",auditNow),"Closed shipment");
ScheduleConflict(()=>OceanInboundScheduleUpdates.Apply(scheduleRequest,[scheduled[0]],"OPERATOR",auditNow),"Deleted shipment");
scheduled=[ScheduleMaster(1)];scheduleRequest=ScheduleRequest(scheduled);
Reject(()=>OceanInboundScheduleUpdates.ValidateRequest(scheduleRequest with {Shipments=[]}),"Empty schedule selection");
Reject(()=>OceanInboundScheduleUpdates.ValidateRequest(scheduleRequest with {Shipments=[scheduleRequest.Shipments[0],scheduleRequest.Shipments[0]]}),"Duplicate schedule IDs");
Reject(()=>OceanInboundScheduleUpdates.ValidateRequest(scheduleRequest with {Eta="2026-02-30"}),"Invalid ETA");
Reject(()=>OceanInboundScheduleUpdates.ValidateRequest(scheduleRequest with {FinalEta="2026-12-14"}),"Final ETA before ETA");
Reject(()=>OceanInboundScheduleUpdates.ValidateRequest(scheduleRequest with {FinalEta="2079-06-07"}),"SQL small date range");
Reject(()=>OceanInboundScheduleUpdates.ValidateRequest(scheduleRequest with {Vessel=""}),"Missing selected vessel");
var maxSelection=Enumerable.Range(1,101).Select(id=>new InboundScheduleRow(id,"revision")).ToList();
Reject(()=>OceanInboundScheduleUpdates.ValidateRequest(scheduleRequest with {Shipments=maxSelection}),"Schedule batch limit");

var packageSources=new List<ContainerPackageSource>{new(1,10,"HOUSE-A",100,20,"TGBU5783964",10),new(2,11,"HOUSE-B",100,20,"TGBU5783964",5),new(3,12,"HOUSE-C",200,20,"TGBU5783964",25),new(4,10,"HOUSE-A",100,21,"OTHERBOX",7)};
var customerGroups=OceanContainerAllocations.Group(packageSources);
var sharedBox=customerGroups.Single(group=>group.ContainerNo=="TGBU5783964");
Check(sharedBox.Packages==40&&sharedBox.Customers.Length==2,"Container package totals group by customer, not by house");
Check(sharedBox.Customers.Single(customer=>customer.CustomerId==100).Packages==15,"Repeated customer houses combine their container allocation packages");
Check(sharedBox.Customers.Single(customer=>customer.CustomerId==100).HouseIds.SequenceEqual(new[]{10,11}),"Allocation retains all source house IDs");
Check(customerGroups.Single(group=>group.ContainerNo=="OTHERBOX").Packages==7,"Customer packages remain separate between containers");
Reject(()=>OceanContainerAllocations.Group([packageSources[0] with {Packages=-1}]),"Negative package allocation");
Reject(()=>OceanContainerAllocations.Group([packageSources[0],packageSources[0]]),"Duplicate allocation source row");
Reject(()=>OceanContainerAllocations.Group([packageSources[0],packageSources[1] with {ContainerId=999}]),"Duplicate physical container numbers");
Check(OceanContainerAllocations.Group([packageSources[0] with {CustomerId=0}])[0].Customers[0].CustomerId==0,"Missing customers remain visible rather than shifting charges to others");
var packageRevision=OceanContainerAllocations.Revision(1,"OI-53953","MBL","LA",packageSources);
Check(packageRevision==OceanContainerAllocations.Revision(1,"OI-53953","MBL","LA",packageSources.AsEnumerable().Reverse()),"Allocation revision order is stable");
Check(packageRevision!=OceanContainerAllocations.Revision(1,"OI-53953","MBL","LA",packageSources.Select(row=>row.AllocationId==1?row with {Packages=11}:row)),"Changed package totals invalidate invoice preparation");
Check(packageRevision!=OceanContainerAllocations.Revision(1,"OI-53953","MBL","LA",packageSources.Select(row=>row.AllocationId==1?row with {CustomerId=300}:row)),"Changed house customers invalidate invoice preparation");
Console.WriteLine($"PASS: {passed} ocean inbound schema, validation, ownership, precision and revision checks. No database writes performed.");

// Location mapping normalization, role isolation and PLUS-only source identifiers.
Check(OceanLocationMappings.Normalize(" Pusan, Korea ")==OceanLocationMappings.Normalize("PUSAN KOREA"),"Location punctuation/case normalization");
Check(OceanLocationMappings.Normalize("PUSAN")!=OceanLocationMappings.Normalize("BUSAN"),"Aliases require confirmation");
Check(OceanLocationMappings.Normalize("PORTLAND OR")!=OceanLocationMappings.Normalize("PORTLAND ME"),"State distinctions retained");
Check(OceanLocationMappings.ValidType("destination")&&!OceanLocationMappings.ValidType("other"),"Location role allowlist");
Reject(()=>OceanLocationMappings.Validate("other","BUSAN"),"Invalid mapping role");
var linkMaster=OceanInboundDocuments.New<TOimmain>();
Reject(()=>service.Apply(linkMaster,Row(0,"m",("fMblno","TEST"),("fAgent",1),("fLoadingPort","BUSAN")),OceanInboundSchema.Master),"Unmapped MBL port cannot save");
var connectionBuilder=new Microsoft.Data.SqlClient.SqlConnectionStringBuilder(OceanLocationMappings.Connection("Server=localhost;Database=PlusSupplment;Integrated Security=true"));
Check(connectionBuilder.InitialCatalog=="PlusSupplment","Mapping storage restricted to supplement database");
if(args.Length==1&&args[0]=="--mapping-sql"){
 var cfg=JsonDocument.Parse(File.ReadAllText(@"\\192.168.20.8\c$\ProgramData\3PlusAccountsPayable\settings.json"));
 var plus=cfg.RootElement.GetProperty("ConnectionStrings").GetProperty("SupplementDatabase").GetString()!;
 await using var sql=new Microsoft.Data.SqlClient.SqlConnection(OceanLocationMappings.Connection(plus));await sql.OpenAsync();
 await using var tx=(Microsoft.Data.SqlClient.SqlTransaction)await sql.BeginTransactionAsync(System.Data.IsolationLevel.Serializable);
 var source="__CODEX_LOCATION_"+Guid.NewGuid().ToString("N");
 var saved=await OceanLocationMappings.Save(sql,tx,"loading",source,101,"TEST","TEST PORT",null,"TEST",default);
 var repeat=await OceanLocationMappings.Save(sql,tx,"loading",source.ToLowerInvariant(),101,"TEST","TEST PORT",null,"TEST",default);
 Check(saved.Id==repeat.Id&&repeat.Version==1,"Repeat confirmations do not duplicate mapping");
 var separate=await OceanLocationMappings.Save(sql,tx,"destination",source,202,"TEST2","TEST DEST",null,"TEST",default);
 Check(separate.Id!=saved.Id,"Destination mappings isolated from loading port");
 try{await OceanLocationMappings.Save(sql,tx,"loading",source,303,"TEST3","THIRD",null,"TEST",default);throw new Exception("Expected stale conflict");}catch(OceanLocationMappingConflictException){passed++;}
 var updated=await OceanLocationMappings.Save(sql,tx,"loading",source,303,"TEST3","THIRD",saved.Version,"TEST",default);
 Check(updated.Version==2&&updated.PlusPortId==303,"Explicit replacement increments mapping version");
 try{await OceanLocationMappings.Save(sql,tx,"loading",source,404,"TEST4","FOURTH",saved.Version,"TEST",default);throw new Exception("Expected stale conflict");}catch(OceanLocationMappingConflictException){passed++;}
 await tx.RollbackAsync();
 await using var count=new Microsoft.Data.SqlClient.SqlCommand("SELECT COUNT(*) FROM dbo.OceanLocationMapping WHERE SourceName=@source",sql);count.Parameters.AddWithValue("@source",source);
 Check(Convert.ToInt32(await count.ExecuteScalarAsync())==0,"Mapping integration checks roll back all test rows");
}
Console.WriteLine($"Ocean inbound + location mapping checks: {passed} passed");

var creationGoods=OceanInboundCreation.DefaultGoods(30,new[]{20,20,21,0},new[]{21}).ToList();
Check(creationGoods.Count==1&&creationGoods[0].FOihblid==30&&creationGoods[0].FCntrlinkId==20,"Creation goods only cover distinct allocated containers without operator goods");
Check(creationGoods[0].FPono=="N/A"&&creationGoods[0].FShipUnit=="PLTS"&&creationGoods[0].Rowguid!=Guid.Empty,"PLUS creation goods defaults");
Check(!OceanInboundCreation.DefaultGoods(31,Array.Empty<int>(),Array.Empty<int>()).Any(),"Unallocated house does not inherit other master containers");
var creationMemo=OceanInboundCreation.History(30,"T_OIHMAIN","ryan",new DateTime(2026,12,11,9,30,0));
Check(creationMemo.FTbid==30&&creationMemo.FTbname=="T_OIHMAIN"&&creationMemo.FTitle=="Update History"&&creationMemo.FContents=="12/11/2026 09:30 BY ryan"&&creationMemo.FU1id=="ryan"&&creationMemo.Rowguid!=Guid.Empty,"PLUS history uses signed-in operator and correct house ID");
Console.WriteLine("Ocean inbound creation checks passed.");
