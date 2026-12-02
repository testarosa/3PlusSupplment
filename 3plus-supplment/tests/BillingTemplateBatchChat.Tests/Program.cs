using System.Text.Json;
if(args.Length>0&&args[0]=="request"){
 var payload=new{model="SERVER_DEPLOYMENT",store=false,instructions=BillingTemplateBatchChat.Instructions,input=new[]{new{role="user",content="Today: 2026-12-02. Prepare a template batch for agent Test Agent, template Shared, shipments OI-1 and OI-2 dated today. No agent, template or B/L selection has been confirmed in the portal yet."}},text=new{format=new{type="json_schema",name="crdr_template_batch_chat",strict=true,schema=BillingTemplateBatchChat.Schema()}},max_output_tokens=3500};File.WriteAllText(args[1],JsonSerializer.Serialize(payload));return;
}
if(args.Length>0&&args[0]=="validate"){var reply=BillingTemplateBatchChat.ReadReply(File.ReadAllText(args[1]));Console.WriteLine("Live batch conversation schema validated; shipment count: "+reply.GetProperty("draft").GetProperty("shipmentQueries").GetArrayLength());return;}
var valid=new{message="Select the agent and bills.",action="prepare",draft=new{agentName="Agent",templateName="Shared",shipmentQueries=new[]{"OI-1","OI-2"},invoiceDate="2026-12-01",postDate="2026-12-01"}};
BillingTemplateBatchChat.ReadReply(JsonSerializer.Serialize(valid));
foreach(var invalid in new[]{JsonSerializer.Serialize(valid).Replace("\"prepare\"","\"save\""),JsonSerializer.Serialize(valid).Replace("2026-12-01","2026-02-30")}){try{BillingTemplateBatchChat.ReadReply(invalid);throw new Exception("Invalid plan accepted");}catch(JsonException){}}
Console.WriteLine("Batch chat schema: valid plan accepted, save action and invalid dates rejected.");

var envelope=JsonSerializer.SerializeToElement(new{status="completed",output=new object[]{new{type="reasoning"},new{type="message",content=new[]{new{type="output_text",text=JsonSerializer.Serialize(valid)}}}}});
BillingTemplateBatchChat.ReadResponse(envelope);
foreach(var bad in new[]{"{}","{\"status\":\"incomplete\"}","{\"status\":\"completed\",\"output\":[]}","{\"status\":\"completed\",\"output\":[{\"type\":\"message\",\"content\":[{\"type\":\"refusal\"}]}]}"}){
 try{BillingTemplateBatchChat.ReadResponse(JsonDocument.Parse(bad).RootElement);throw new Exception("Malformed envelope accepted");}catch(JsonException){}
}
Console.WriteLine("Response envelopes: reasoning entries supported; incomplete, missing and refusal outputs rejected.");
