using System.Text.Json;
if(args.Length>0&&args[0]=="request"){
 var source=File.ReadAllText(args[1]);
 var payload=new{model="SERVER_DEPLOYMENT",store=false,instructions=RateWorkbookAi.Instructions,input=new[]{new{role="user",content=source}},text=new{format=new{type="json_schema",name="rate_worksheet_mapping",strict=true,schema=RateWorkbookAi.Schema()}},max_output_tokens=11000};
 File.WriteAllText(args[2],JsonSerializer.Serialize(payload));return;
}
if(args.Length>0&&args[0]=="validate"){
 using var source=JsonDocument.Parse(File.ReadAllText(args[1]));using var output=JsonDocument.Parse(File.ReadAllText(args[2]));RateWorkbookAi.Validate(output.RootElement,source.RootElement.GetProperty("grid"));Console.WriteLine("Live AI mapping validated against source bounds.");return;
}
var grid=JsonSerializer.SerializeToElement(new object[][]{new object[]{"Description","Ontario"},new object[]{"Freight",5200},new object[]{"TOTAL",5200}});
var plan=new {descriptionColumn=0,customer="Customer",currency="USD",effectiveFrom="2026-11-01",effectiveTo="2026-11-14",notes="",warnings="Confirm",lanes=new[]{new{column=1,destination="Ontario",via="LGB",equipment="20DC"}},charges=new[]{new{row=1,category="Ocean",billingUnit="Per Container",conditional=false,notes=""}}};
RateWorkbookAi.Validate(JsonSerializer.SerializeToElement(plan),grid);
foreach(var row in new[]{2,99,-1}){
 var changed=JsonSerializer.SerializeToNode(plan)!;changed["charges"]![0]!["row"]=row;
 try{RateWorkbookAi.Validate(JsonSerializer.SerializeToElement(changed),grid);throw new Exception("Invalid source row accepted");}catch(JsonException){}
}
Console.WriteLine("AI schema validation: valid mapping accepted; totals and out-of-bounds rows rejected.");
