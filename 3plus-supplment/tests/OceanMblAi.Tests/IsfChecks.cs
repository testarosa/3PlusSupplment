using System.Text.Json;
using System.Text.RegularExpressions;

static class IsfChecks
{
    // Simulate the index-only model response. These addresses are test fixture coordinates only.
    public static string Plan(IsfLayout layout)
    {
        var refs=Regex.Matches(layout.Prompt,@"(?m)^(\d+) ([A-Z]+\d+) """).ToDictionary(m=>m.Groups[2].Value,m=>int.Parse(m.Groups[1].Value));
        int[] At(string address)=>refs.TryGetValue(address,out int i)?[i]:[];
        int[] empty=[];
        return JsonSerializer.Serialize(new {
            needsFullExtraction=false,commodity=empty,masterAgent=empty,carrier=empty,
            shipper=At("A3"),consignee=empty,notify=empty,broker=empty,customer=empty
        });
    }
    public static void Run(Action<bool,string> check)
    {
        IsfLayout Form(string number="ABCD123456",string date="2026.12.10",string pair="TEST1234567/SEAL",string name="Company",bool standard=false)
        {
            var form=new IsfLayout();
            form.Sheet("Sheet1");
            form.Cell("E6","ISF Information Sheet");
            form.Cell("A3",name);
            void Line(int row,string left,string value,string right,string other) {
                form.Cell($"A{row}",left);form.Cell($"C{row}",value);
                form.Cell($"E{row}",right);form.Cell($"G{row}",other);
            }
            if(standard){
                form.Cell("A2","1.Manufacturer/Supplier Name & Address");
                form.Cell("A8","2.Seller Name & Address");form.Cell("E8","5.Container Stuffing Location");
                form.Cell("A14","3.Buyer Name & Address");form.Cell("E14","6.Consolidator's Name & Address");
                form.Cell("A20","4.Ship to Party Name & Address");form.Cell("E20","7.Consignee Number");
                form.Cell("E22","8.Importer of Record Number");form.Cell("E24","9.Country of Origin");
                form.Cell("A26","10.HS Code");form.Cell("A28","123456 SAMPLE GOODS");
                Line(36,"Master SCAC Code","ABCD","House SCAC Code","TEST");
            }
            Line(35,"Master B/L No.",number,"House B/L No.","HOUSE1234");
            Line(37,"AMS No.","TESTHOUSE1234","Container No./Seal No",pair);
            Line(38,"Vessel/Voy","SAMPLE SHIP/012E","Unit Q"+(char)96+"ty","40'HC×1");
            Line(39,"Booking No","BOOK1234","Gross Weight","456.78");
            Line(40,"Port of Loading","BUSAN","ETD",date);
            Line(41,"Port of Discharge","LOS ANGELES","ETA","2027-01-04");
            Line(42,"Final Destination","DALLAS","ETA","2027-01-07");
            return form;
        }
        var known=Form(standard:true);
        check(known.TryDraft("cold",false) is JsonElement first &&
            first.GetProperty("shipments")[0].GetProperty("fields").GetProperty("fmCommodity").GetString()=="SAMPLE GOODS","Standard form without prior AI");
        known.Cell("A29","Broker: Additional company");
        check(known.TryDraft("cold",false)==null && Form(name:"Notify Party",standard:true).TryDraft("cold",true)==null,
            "Unrecognized cells and supplemental party labels require AI");
        check(Form(pair:"invalid",standard:true).TryDraft("cold",false)==null,"Invalid standard form must fall back");
        var form=Form();
        check(form.Eligible && form.TryDraft("master/test",false)==null,"Unseen form needs AI");
        var plan=Plan(form);
        if(Environment.GetEnvironmentVariable("ISF_SYNTHETIC_TEST") is {Length:>0} path)
            File.WriteAllText(path,JsonSerializer.Serialize(new {store=false,instructions=IsfLayout.Instructions,
                input=form.Prompt,text=new {format=new {type="json_schema",name="isf_layout",strict=true,schema=IsfLayout.Schema}},max_output_tokens=1800}));
        check(form.TryDraft("master/test",false,"{}")==null && form.TryDraft("master/test",false,plan.Replace("[2]","[999]"))==null,"Bad plan rejected");
        check(form.TryDraft("master/test",false,plan.Replace("false","true"))==null,"Full extraction requested");
        check(form.TryDraft("master/test",false,plan.Replace("[2]","[4]"))==null,"Transport cell cannot become a party");
        var minimal="""{"commodity":[],"masterAgent":[],"carrier":[],"shipper":[],"consignee":[],"notify":[],"broker":[],"customer":[],"needsFullExtraction":false}""";
        check(form.TryDraft("minimal/test",false,minimal) is JsonElement parsed &&
            parsed.GetProperty("shipments")[0].GetProperty("fields").GetProperty("fVoyage").GetString()=="012E",
            "No supplemental indexes required for labeled shipment details");
        check(form.TryDraft("master/test",false,plan)!=null,"Valid hybrid result");
        var next=(JsonElement)Form("ABCD543210","2026-12-12","TEST7654321/NEW").TryDraft("master/test",false)!;
        var shipment=next.GetProperty("shipments")[0];
        check(shipment.GetProperty("fields").GetProperty("fMblno").GetString()=="ABCD543210" &&
            shipment.GetProperty("fields").GetProperty("fEtd").GetString()=="2026-12-12" &&
            shipment.GetProperty("containers")[0].GetProperty("fSealNo").GetString()=="NEW","Cache reads fresh values");
        check(Form(name:"Different").TryDraft("master/test",false)==null && form.TryDraft("master/other",false)==null,"Layout and user isolation");
        check(Form(date:"12/10/26").TryDraft("master/test",false)==null && Form(pair:"invalid").TryDraft("master/test",false)==null,"Ambiguity requires full AI");
        check(form.TryDraft("house/test",true)==null && form.TryDraft("house/test",true,plan)!=null,"House upload uses a separate layout");
        form.Sheet("Details");form.Cell("A1","Another HBL");
        check(!form.Eligible,"Multi-sheet fallback");
    }
}
