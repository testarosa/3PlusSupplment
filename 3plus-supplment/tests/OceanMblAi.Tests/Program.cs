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
using(var book=Book($"<worksheet xmlns='{ns}'><sheetData><row r='1'><c r='A1' t='s'><v>0</v></c><c r='B1' s='0'><v>46000</v></c><c r='C1'><f>HYPERLINK(\"https://example.invalid\")</f><v>42</v></c></row></sheetData></worksheet>",$"<sst xmlns='{ns}'><si><t>MBL TEST</t></si></sst>",$"<styleSheet xmlns='{ns}'><cellXfs><xf numFmtId='14'/></cellXfs></styleSheet>")){
 var text=OceanMblExtraction.Workbook(book);Check(text.Contains("MBL TEST")&&text.Contains("2025-12-09")&&text.Contains("42")&&!text.Contains("example.invalid"),"Typed cells, cached formulas and dates must survive safely.");
 Check(OceanMblExtraction.Workbook(book,true)==text,"An XLS filename/content-type hint must not misread an OOXML workbook.");
}
using(var book=Book("<!DOCTYPE x [<!ENTITY y SYSTEM 'file:///bad'>]><worksheet>&y;</worksheet>")){try{OceanMblExtraction.Workbook(book);throw new Exception("DTD accepted");}catch(System.Xml.XmlException){}}
Check(OceanMblExtraction.Read("{}") is null,"Malformed AI response rejected.");
var good="""{"shipments":[{"fields":{"fMblno":"EGLV123","fEtd":"2026-12-10"},"shipperName":"RAMSES","carrierName":null,"containers":[],"warnings":[]}]}""";
Check(OceanMblExtraction.Read(good)!=null,"Reliable MBL accepted.");Check(OceanMblExtraction.Read(good.Replace("2026-12-10","2026-02-30"))==null,"Invalid date rejected.");Check(OceanMblExtraction.Read(good.Replace("fEtd","fAgent"))==null,"AI cannot supply company IDs.");
var houseDraft="""{"complete":true,"shipments":[],"unassignedHouses":[{"fields":{"fHblno":"HBL1","fPkgs":18},"parties":{"shipperName":"SHIPPER"},"containers":[{"containerNumber":"TEMU7664809","fPkgs":18}],"warnings":[]}]}""";
Check(OceanMblExtraction.Read(houseDraft)!=null,"Unassigned HBLs can be reviewed without inventing a master.");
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
if(args.Length>0){
 var samples=args[0];var outputs=args[1];Directory.CreateDirectory(outputs);
 foreach(var file in Directory.GetFiles(samples).Where(file=>file.EndsWith(".xls",StringComparison.OrdinalIgnoreCase)||file.EndsWith(".xlsx",StringComparison.OrdinalIgnoreCase))){using var input=File.OpenRead(file);var text=OceanMblExtraction.Workbook(input);File.WriteAllText(Path.Combine(outputs,Path.GetFileName(file)+".txt"),text);Console.WriteLine($"Read {Path.GetFileName(file)}: {text.Length} characters");}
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
