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
Console.WriteLine($"PASS: {passed} ocean inbound schema, validation, ownership, precision and revision checks. No database writes performed.");
