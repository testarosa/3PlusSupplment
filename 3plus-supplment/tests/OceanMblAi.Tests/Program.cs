using System.IO.Compression;
using System.Text.Json;
using System.Net.Http.Json;

void Check(bool ok,string message){if(!ok)throw new Exception(message);}
MemoryStream Book(string sheet,string? shared=null,string? styles=null){
 var stream=new MemoryStream();using(var zip=new ZipArchive(stream,ZipArchiveMode.Create,true)){
  void Add(string name,string text){using var writer=new StreamWriter(zip.CreateEntry(name).Open());writer.Write(text);}
  Add("xl/worksheets/sheet1.xml",sheet);if(shared!=null)Add("xl/sharedStrings.xml",shared);if(styles!=null)Add("xl/styles.xml",styles);
 }stream.Position=0;return stream;
}
const string ns="http://schemas.openxmlformats.org/spreadsheetml/2006/main";
LegacyWorkbookChecks.Run(Check);
IsfChecks.Run(Check);
Check(BillPdf.Prepare(new MemoryStream("%PDF-damaged"u8.ToArray()),true)==null,"Malformed PDF uses standard processing");
using(var book=Book($"<worksheet xmlns='{ns}'><sheetData><row r='1'><c r='A1' t='s'><v>0</v></c><c r='B1' s='0'><v>46000</v></c><c r='C1'><f>HYPERLINK(\"https://example.invalid\")</f><v>42</v></c></row></sheetData></worksheet>",$"<sst xmlns='{ns}'><si><t>MBL TEST</t></si></sst>",$"<styleSheet xmlns='{ns}'><cellXfs><xf numFmtId='14'/></cellXfs></styleSheet>")){
 var text=OceanMblExtraction.Workbook(book);Check(text.Contains("MBL TEST")&&text.Contains("2025-12-09")&&text.Contains("42")&&!text.Contains("example.invalid"),"Typed cells, cached formulas and dates must survive safely.");
 Check(OceanMblExtraction.Workbook(book,true)==text,"An XLS filename/content-type hint must not misread an OOXML workbook.");
}
using(var book=Book("<!DOCTYPE x [<!ENTITY y SYSTEM 'file:///bad'>]><worksheet>&y;</worksheet>")){try{OceanMblExtraction.Workbook(book);throw new Exception("DTD accepted");}catch(System.Xml.XmlException){}}
Check(OceanMblExtraction.Read("{}") is null,"Malformed AI response rejected.");
var good="""{"shipments":[{"fields":{"fMblno":"EGLV123","fEtd":"2026-12-10"},"shipperName":"RAMSES","carrierName":null,"containers":[],"warnings":[]}]}""";
var multi=good.Insert(1, "\"documentKind\":\"master\",")
    .Replace("\"fields\":{", """
    "vesselLegs":[{"name":"FEEDER","voyage":"01"},{"name":"CONNECTOR","voyage":"02"},{"name":"MOTHER","voyage":"03E"}],
    "fields":{"fVessel":"FEEDER","fVoyage":"01",
    """);
JsonElement MasterFields(string json)=>((JsonElement)OceanMblExtraction.Read(json)!).GetProperty("shipments")[0].GetProperty("fields");
Check(MasterFields(multi).GetProperty("fVessel").GetString()=="MOTHER" && MasterFields(multi).GetProperty("fVoyage").GetString()=="03E","Last MBL vessel and its own voyage win.");
Check(MasterFields(multi.Replace("\"03E\"","null")).GetProperty("fVoyage").ValueKind==JsonValueKind.Null,"Missing mother voyage must not inherit a feeder voyage.");
Check(OceanMblExtraction.Read(good)!=null,"Reliable MBL accepted.");Check(OceanMblExtraction.Read(good.Replace("2026-12-10","2026-02-30"))==null,"Invalid date rejected.");Check(OceanMblExtraction.Read(good.Replace("fEtd","fAgent"))==null,"AI cannot supply company IDs.");
var houseDraft="""{"complete":true,"shipments":[],"unassignedHouses":[{"fields":{"fHblno":"HBL1","fPkgs":18},"parties":{"shipperName":"SHIPPER"},"containers":[{"containerNumber":"TEMU7664809","fPkgs":18}],"warnings":[]}]}""";
Check(OceanMblExtraction.Read(houseDraft)!=null,"Unassigned HBLs can be reviewed without inventing a master.");
using(var spec=JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"contract.json")))){
 var prompt=spec.RootElement.GetProperty("instructions").GetString()!;
 var mbl=OceanMblExtraction.Instructions(prompt,"master");
 var hbl=OceanMblExtraction.Instructions(prompt,"house");
 Check(mbl.Contains("fLoadingPort")&&!mbl.Contains("ALL HOUSE bills")&&mbl.Contains("unassignedHouses empty"),"Master skips rider houses.");
 Check(hbl.Contains("parties.customerName")&&!hbl.Contains("fLoadingPort")&&hbl.Contains("unassignedHouses"),"House skips master routing.");
 var full=spec.RootElement.GetProperty("schema");
 var compact=OceanMblExtraction.HouseSchema(full);
 JsonElement Shipment(JsonElement schema)=>schema.GetProperty("properties").GetProperty("shipments").GetProperty("items").GetProperty("properties");
 Check(Shipment(full).TryGetProperty("containers",out _)&&!Shipment(compact).TryGetProperty("containers",out _),"Only house schema skips master equipment.");
 Check(Shipment(compact).GetProperty("fields").GetProperty("required").GetArrayLength()==1,"Only the linking number is requested.");
 Check(JsonElement.DeepEquals(Shipment(full).GetProperty("houses"),Shipment(compact).GetProperty("houses")),"House cargo and party contract preserved.");
}
var linkedHouse="""{"complete":true,"documentKind":"house","shipments":[{"fields":{"fMblno":"M1"},"houses":[{"fields":{"fHblno":"H1","fPkgs":3},"parties":{},"containers":[],"warnings":[]}],"warnings":[]}],"unassignedHouses":[]}""";
Check(OceanMblExtraction.ReadHouse(linkedHouse)!=null && OceanMblExtraction.ReadHouse(houseDraft)!=null,"Compact and unassigned house bills accepted.");
Check(OceanMblExtraction.ReadHouse(linkedHouse.Replace("M1",""))==null && OceanMblExtraction.ReadHouse(linkedHouse.Replace(":3",":-3"))==null,"Invalid links and negative quantities rejected.");
var releaseDraft=linkedHouse.Replace("\"fPkgs\":3","\"fPkgs\":3,\"releaseKind\":\"original\",\"fObldate\":\"2026-12-05\"");
Check(OceanMblExtraction.ReadHouse(releaseDraft)!=null,"Original and received date accepted");
Check(OceanMblExtraction.ReadHouse(releaseDraft.Replace("original","other"))==null,"Unexpected release type rejected");
Check(OceanMblExtraction.ReadHouse(releaseDraft.Replace("2026-12-05","2026-02-30"))==null,"Invalid receipt date rejected");
var itDraft=houseDraft.Replace("\"fHblno\":\"HBL1\"","\"fHblno\":\"HBL1\",\"fItno\":\"IT123456789\",\"fItdate\":\"2026-12-11\",\"fItplace\":\"LOS ANGELES\"");
Check(OceanMblExtraction.Read(itDraft)!=null,"House I.T. number, date and place are accepted.");
Check(OceanMblExtraction.Read(itDraft.Replace("2026-12-11","2026-02-30"))==null,"Invalid I.T. date is rejected.");
Check(OceanMblExtraction.Read(itDraft.Replace("2026-12-11","2080-01-01"))==null,"I.T. dates respect the PLUS date range.");
Check(OceanMblExtraction.Read(houseDraft.Replace("\"complete\":true","\"complete\":false"))==null,"Incomplete extraction rejected.");
Check(OceanMblExtraction.Read(houseDraft.Replace("\"fPkgs\":18","\"fPkgs\":18.5"))==null,"Fractional package quantities rejected.");
Check(OceanMblExtraction.Read(houseDraft.Replace("\"fHblno\":\"HBL1\"","\"fHblno\":\"HBL1\",\"fCustomer\":123"))==null,"HBL company IDs cannot be supplied by AI.");
Check(OceanMblExtraction.Instructions("BASE", "house").Contains("unassignedHouses"), "House upload context must preserve unlinked HBLs.");
Check(OceanMblExtraction.Instructions("BASE", null)=="BASE", "Existing extraction callers keep their instructions.");
using(var renamedLegacy=LegacyWorkbookChecks.CreateWorkbook())Check(OceanMblExtraction.Workbook(renamedLegacy).Contains("MBL TEST"),"Legacy XLS content is recognized even with an XLSX hint.");
Check(!OceanMblExtraction.TryWorkbookFormat("%PDF-test"u8,out _),"PDF renamed to XLS is still rejected.");
Check(!OceanMblExtraction.TryWorkbookFormat("<html>"u8,out _),"HTML renamed to XLS is still rejected.");
Check(!OceanMblExtraction.TryWorkbookFormat("PK"u8,out _),"Truncated workbook signatures are rejected.");
Check(OceanMblExtraction.ReasoningEffort(" LOW ")=="low","Explicit low effort setting is normalized.");
Check(OceanMblExtraction.ReasoningEffort(null)==null&&OceanMblExtraction.ReasoningEffort("invalid")==null,"Unconfigured or unsupported effort does not change existing requests.");
Console.WriteLine("Ocean MBL parser/validation checks passed.");
if(args.FirstOrDefault()=="--pdf"){
 foreach(var path in args.Skip(1)){
    using var stream=new MemoryStream(File.ReadAllBytes(path));
    var isHouse=path.Contains("RSQCK");
    var watch=System.Diagnostics.Stopwatch.StartNew();
    var pdf=BillPdf.Prepare(stream,isHouse)??throw new Exception("Expected recognized B/L");
    using var contract=JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"contract.json")));
    var schema=contract.RootElement.GetProperty("schema");
    var reduced=pdf.Reduce(isHouse?OceanMblExtraction.HouseSchema(schema):schema);
    var output=isHouse?
        """{"fields":{"fAmsblno":null,"fIsfno":null,"fCustRefNo":null,"fReceiptPlace":"BUSAN, KOREA","fCommodity":"SAMPLE GOODS","fLbs":null,"fItno":null,"fItdate":null,"fItplace":null},"parties":{"customerName":null,"shipperName":"EXAMPLE EXPORT CO.","consigneeName":"EXAMPLE IMPORT LLC\n123 MAIN ST\nSAMPLE CITY, AZ 85200\nUSA","notifyName":"=consignee","brokerName":null},"warnings":[],"masterNumber":null,"needsFullPdf":false}""":
        """{"needsFullPdf":false,"fields":{"fLoadingPort":"BUSAN"},"vesselLegs":[{"name":"FEEDER","voyage":"01"},{"name":"HMM NURI","voyage":"022E"}],"shipperName":null,"carrierName":null,"warnings":[]}""";
    var draft=(JsonElement)pdf.Restore(output)!;
    var row=draft.GetProperty(isHouse?"unassignedHouses":"shipments")[0];
    var equipment=row.GetProperty("containers");
    Check(equipment.GetArrayLength()==3 && equipment[2].GetProperty(isHouse?"containerNumber":"fContainerNo").GetString()=="BEAU4510020","All 3 containers including attached list");
    if(isHouse){
        var fields=row.GetProperty("fields");
        Check(fields.GetProperty("fDescription").GetString()!.Contains("SAID TO CONTAIN:\n\nLITHIUM NICKEL") &&
            fields.GetProperty("fMark").GetString()!.Contains("PP Flacon Bag") &&
            fields.GetProperty("fMarkGross").GetString()=="30,968.680 KGS","Preserve body columns");
        Check(!reduced.GetRawText().Contains("fDescription"),"Local fields excluded from model response");
    }else Check(equipment[2].GetProperty("fPkgs").GetInt32()==22 && equipment[2].GetProperty("fSealNo").GetString()=="YMAX321464","Attached row quantities");
    if(isHouse){
        var f=row.GetProperty("fields");
        Check(f.GetProperty("fHblno").GetString()=="RSQCK2611014" && f.GetProperty("fPkgs").GetInt32()==62 &&
            f.GetProperty("fKgs").GetDecimal()==30968.680m && f.GetProperty("fCbm").GetDecimal()==43.58m,"Printed HBL totals");
        Check(row.GetProperty("parties").GetProperty("notifyName").GetString()==
            "EXAMPLE IMPORT LLC\n123 MAIN ST\nSAMPLE CITY, AZ 85200\nUSA","Same as consignee");
        Check(pdf.Restore(output.Replace("false","true"))==null && pdf.Restore(output.Replace("\"masterNumber\":null","\"masterNumber\":\"W360960192\""))==null,"Ambiguity and booking mislink fallback");
        if(Environment.GetEnvironmentVariable("HBL_TEST_REQUEST") is {Length:>0} target)
            File.WriteAllText(target,JsonSerializer.Serialize(new {store=false,instructions=pdf.Instructions(),
                input="1:48:25 Consignor/Shipper\n1:60:26 EXAMPLE EXPORT CO.\n1:77:347 B/L No.\n1:77:410 SAMPLE123456\n1:101:361 BILL OF LADING COPY\n1:119:21 Consignee\n1:132:24 EXAMPLE IMPORT LLC\n1:144:25 123 MAIN ST, SAMPLE CITY, AZ 85200, USA\n1:191:21 Notify Party\n1:204:24 SAME AS ABOVE\n1:259:160 Place of Receipt\n1:269:163 BUSAN, KOREA\n1:341:246 Description of Goods\n1:395:250 SAMPLE GOODS\n1:498:250 Booking No. : W00000000",
                text=new {format=new {type="json_schema",name="ocean_house_bill",strict=true,schema=reduced}},max_output_tokens=24000}));
    }else {
        Check(pdf.Restore(output.Replace("false","true"))==null,"Reject ambiguous AI result");
        var f=row.GetProperty("fields");
        Check(f.GetProperty("fMblno").GetString()=="YMJAW360960192" && f.GetProperty("fVessel").GetString()=="HMM NURI" &&
            f.GetProperty("fVoyage").GetString()=="022E","Use local MBL and the last vessel and voyage");
        Check(!reduced.GetRawText().Contains("fMblno") && !reduced.GetRawText().Contains("houses"),"Single master supplemental schema");
        if(Environment.GetEnvironmentVariable("MBL_TEST_REQUEST") is {Length:>0} target)
            File.WriteAllText(target,JsonSerializer.Serialize(new {store=false,instructions=pdf.Instructions(),
                input="1:38:97 EXAMPLE CARRIER CO.\n1:57:399 SEA WAYBILL\n1:73:24 Shipper\n1:73:464 B/L No.\n1:74:64 EXAMPLE LOGISTICS LTD.\n1:84:466 TEST123456789\n1:295:106 022E\n1:296:23 Vessel\n1:296:75 Voy No.\n1:296:227 Port of Loading\n1:306:22 SAMPLE VESSEL\n1:306:226 BUSAN,KOREA\n1:318:23 Port of Discharge\n1:318:227 Place of Delivery\n1:327:22 LOS ANGELES,CA\n1:327:226 LOS ANGELES,CA\n1:390:232 SAMPLE GOODS\n2:65:31 ATTACHED LIST\n2:65:133 SAMPLE VESSEL\n2:65:343 022E\n2:88:31 B/L NO :\n2:88:115 TEST123456789",
                text=new {format=new {type="json_schema",name="ocean_master_bill",strict=true,schema=reduced}},max_output_tokens=24000}));
    }
    Check(BillPdf.Prepare(stream,!isHouse)==null,"Never use the wrong upload role");
    Console.WriteLine($"PDF checks passed in {watch.ElapsedMilliseconds} ms");
 }
 return;
}
if(args.Length>0){
 var samples=args[0];var outputs=args[1];Directory.CreateDirectory(outputs);
 foreach(var file in Directory.GetFiles(samples).Where(file=>file.EndsWith(".xls",StringComparison.OrdinalIgnoreCase)||file.EndsWith(".xlsx",StringComparison.OrdinalIgnoreCase))){using var input=File.OpenRead(file);var elapsed=System.Diagnostics.Stopwatch.StartNew();var layout=new IsfLayout();var text=OceanMblExtraction.Workbook(input,false,layout);
 if(args.Contains("--layout") && layout.Eligible){
   if(args.Contains("--standard")){
      var cold=layout.TryDraft("fresh/"+Guid.NewGuid(),false);
      elapsed.Stop();
      Check(cold is JsonElement,"Cold start must recognize the standard filing without an AI plan");
      var record=((JsonElement)cold!).GetProperty("shipments")[0];
      var house=record.GetProperty("houses")[0];
      Check(house.GetProperty("parties").GetProperty("customerName").ValueKind==JsonValueKind.Null,"No inferred bill-to");
      if(Path.GetFileName(file).StartsWith("RSQCK")){
        Check(record.GetProperty("fields").GetProperty("fMblno").GetString()=="YMJAW360960192" &&
            house.GetProperty("fields").GetProperty("fHblno").GetString()=="RSQCK2611014" &&
            house.GetProperty("fields").GetProperty("fCommodity").GetString()=="LITHIUM NICKEL COBALT MANGANESE OXIDE" &&
            record.GetProperty("containers").GetArrayLength()==3,"Standard filing identifiers, cargo and container count");
      }
      Check(layout.TryDraft("house/"+Guid.NewGuid(),true)!=null,"Cold house upload");
      Console.WriteLine($"Built-in layout passed in {elapsed.Elapsed.TotalMilliseconds:F1} ms");
   }
   var plan=IsfChecks.Plan(layout);
   Check(layout.TryDraft("sample",false,plan)!=null,"ISF sample plan");
   var timer=System.Diagnostics.Stopwatch.StartNew();
   input.Position=0;var again=new IsfLayout();OceanMblExtraction.Workbook(input,false,again);
   Check(again.TryDraft("sample",false)!=null,"ISF sample reuse");
   Console.WriteLine($"Reused layout in {timer.Elapsed.TotalMilliseconds:F1} ms");
 }else if(args.Contains("--layout"))Console.WriteLine("Full AI fallback");
 File.WriteAllText(Path.Combine(outputs,Path.GetFileName(file)+".txt"),text);Console.WriteLine($"Read {Path.GetFileName(file)}: {text.Length} characters");}
 if(args.Contains("--ai")){
  using var config=JsonDocument.Parse(File.ReadAllText(@"\\192.168.20.8\c$\ProgramData\3PlusPortalGateway\azure.json"));var azure=config.RootElement.GetProperty("AzureExtraction");
  using var contract=JsonDocument.Parse(File.ReadAllText("server/oceanMblExtractionContract.json"));using var http=new HttpClient{Timeout=TimeSpan.FromSeconds(120)};
  foreach(var file in Directory.GetFiles(samples)){
   object doc;if(file.EndsWith(".xls",StringComparison.OrdinalIgnoreCase)||file.EndsWith(".xlsx",StringComparison.OrdinalIgnoreCase)){using var input=File.OpenRead(file);doc=new{type="input_text",text=OceanMblExtraction.Workbook(input)};}else doc=new{type="input_file",filename=Path.GetFileName(file),file_data="data:application/pdf;base64,"+Convert.ToBase64String(File.ReadAllBytes(file))};
   using var request=new HttpRequestMessage(HttpMethod.Post,azure.GetProperty("Endpoint").GetString()!.TrimEnd('/')+"/openai/v1/responses");request.Headers.Add("api-key",azure.GetProperty("ApiKey").GetString());request.Content=JsonContent.Create(new{model=azure.GetProperty("Deployment").GetString(),store=false,instructions=OceanMblExtraction.Instructions(contract.RootElement.GetProperty("instructions").GetString()!,args.Contains("--house")?"house":args.Contains("--master")?"master":null),input=new[]{new{role="user",content=new[]{doc}}},text=new{format=new{type="json_schema",name="ocean_master_bill",strict=true,schema=contract.RootElement.GetProperty("schema")}},max_output_tokens=24000,reasoning=args.Contains("--low")?new {effort="low"}:args.Contains("--none")?new {effort="none"}:null},options:new JsonSerializerOptions{DefaultIgnoreCondition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull});
   var elapsed=System.Diagnostics.Stopwatch.StartNew();using var response=await http.SendAsync(request);Check(response.IsSuccessStatusCode,$"AI HTTP {(int)response.StatusCode} for {Path.GetFileName(file)}");using var result=JsonDocument.Parse(await response.Content.ReadAsStringAsync());Check(result.RootElement.GetProperty("status").GetString()=="completed","Incomplete AI response");var output=result.RootElement.GetProperty("output").EnumerateArray().Where(x=>x.GetProperty("type").GetString()=="message").SelectMany(x=>x.GetProperty("content").EnumerateArray()).First(x=>x.GetProperty("type").GetString()=="output_text").GetProperty("text").GetString()!;
   Check(OceanMblExtraction.Read(output)!=null,$"Invalid extraction {Path.GetFileName(file)}");File.WriteAllText(Path.Combine(outputs,Path.GetFileName(file)+".json"),output);Console.WriteLine("AI verified "+Path.GetFileName(file));Console.WriteLine($"AI elapsed: {elapsed.Elapsed.TotalSeconds:F2}s; usage: {result.RootElement.GetProperty("usage").GetRawText()}");
  }
 }
}
