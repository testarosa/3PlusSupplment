using System.IO.Compression;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Linq;

static class OceanMblExtraction
{
    public static readonly string[] Fields = ["fMblno", "fAgentRefNo", "fmCommodity", "fVessel", "fVoyage", "fLoadingPort", "fDisCharge", "fFinalDest", "fEtd", "fEta", "fFeta", "fLclfcl", "fMoveType"];
    public static object? Read(string output)
    {
        try { return ReadCore(output); }
        catch(Exception error) when(error is JsonException or InvalidOperationException or KeyNotFoundException or FormatException or OverflowException) { return null; }
    }
    private static object? ReadCore(string output)
    {
        using var json = JsonDocument.Parse(output);
        var root = json.RootElement;
        if (!root.TryGetProperty("shipments", out var shipments) || shipments.ValueKind != JsonValueKind.Array || shipments.GetArrayLength() is < 1 or > 20) return null;
        foreach (var shipment in shipments.EnumerateArray()) {
            var fields = shipment.GetProperty("fields");
            foreach (var field in fields.EnumerateObject()) {
                if (!Fields.Contains(field.Name) || field.Value.ValueKind is not (JsonValueKind.Null or JsonValueKind.String)) return null;
                var text = field.Value.GetString();
                if (text?.Length > 500 || text is not null && new[] {"fEtd", "fEta", "fFeta"}.Contains(field.Name) &&
                    (!DateOnly.TryParseExact(text, "yyyy-MM-dd", out var date) || date.Year < 1900 || date > new DateOnly(2079,6,6))) return null;
            }
            if (!fields.TryGetProperty("fMblno",out var mbl) || string.IsNullOrWhiteSpace(mbl.GetString()) || mbl.GetString()!.Length > 100) return null;
            foreach (var key in new[]{"shipperName","carrierName"}) if (shipment.GetProperty(key).ValueKind is not (JsonValueKind.String or JsonValueKind.Null) || shipment.GetProperty(key).GetString()?.Length > 500) return null;
            var containers=shipment.GetProperty("containers");
            if(containers.ValueKind!=JsonValueKind.Array || containers.GetArrayLength()>300) return null;
            foreach(var container in containers.EnumerateArray()) {
                foreach(var field in container.EnumerateObject()) {
                    if(new[]{"fContainerNo","fSealNo","fConType"}.Contains(field.Name)) { if(field.Value.ValueKind is not(JsonValueKind.String or JsonValueKind.Null) || field.Value.GetString()?.Length>100)return null; }
                    else if(new[]{"fPkgs","fKgs","fLbs"}.Contains(field.Name)) { if(field.Value.ValueKind!=JsonValueKind.Null && (field.Value.ValueKind!=JsonValueKind.Number||!field.Value.TryGetDecimal(out var n)||n<0||n>100000000))return null; }
                    else return null;
                }
                if(string.IsNullOrWhiteSpace(container.GetProperty("fContainerNo").GetString()))return null;
            }
            if(shipment.GetProperty("warnings").ValueKind!=JsonValueKind.Array || shipment.GetProperty("warnings").GetArrayLength()>30 || shipment.GetProperty("warnings").EnumerateArray().Any(w=>w.ValueKind!=JsonValueKind.String||w.GetString()!.Length>1000))return null;
        }
        return root.Clone();
    }

    // Only cell data is read. Macros, external links, formulas and embedded objects are never executed.
    public static string Workbook(Stream source)
    {
        source.Position=0;
        using var zip=new ZipArchive(source,ZipArchiveMode.Read,true);
        if(zip.Entries.Count>300 || zip.Entries.Sum(e=>e.Length)>8*1024*1024)throw new InvalidDataException();
        XDocument ReadXml(ZipArchiveEntry entry) {
            using var stream=entry.Open();
            using var reader=XmlReader.Create(stream,new XmlReaderSettings{DtdProcessing=DtdProcessing.Prohibit,XmlResolver=null,MaxCharactersInDocument=8*1024*1024});
            return XDocument.Load(reader);
        }
        XNamespace ns="http://schemas.openxmlformats.org/spreadsheetml/2006/main";
        var strings=zip.GetEntry("xl/sharedStrings.xml") is {} shared?ReadXml(shared).Descendants(ns+"si").Select(si=>string.Concat(si.Descendants(ns+"t").Select(t=>t.Value))).ToArray():[];
        var styles=zip.GetEntry("xl/styles.xml") is {} style?ReadXml(style):null;
        var custom=styles?.Descendants(ns+"numFmt").ToDictionary(x=>(int)x.Attribute("numFmtId")!,x=>(string?)x.Attribute("formatCode")??"")??[];
        var dateStyles=styles?.Root?.Element(ns+"cellXfs")?.Elements(ns+"xf").Select(x=>(int?)x.Attribute("numFmtId")??0).Select(id=>id is >=14 and <=22 or >=45 and <=47 || custom.TryGetValue(id,out var fmt)&&Regex.IsMatch(Regex.Replace(fmt,"\"[^\"]*\"|\\\\.",""),"[yd]",RegexOptions.IgnoreCase)).ToArray()??[];
        var text=new StringBuilder("Workbook cell data (untrusted). Dates are ISO when the cell has a date format. Formula cells use their saved cached value only.\n");
        var sheets=zip.Entries.Where(e=>Regex.IsMatch(e.FullName,@"^xl/worksheets/sheet\d+\.xml$")).ToArray();
        var date1904=zip.GetEntry("xl/workbook.xml") is {} wb && (string?)ReadXml(wb).Root?.Element(ns+"workbookPr")?.Attribute("date1904") is "1" or "true";
        if(sheets.Length is <1 or >30)throw new InvalidDataException();
        foreach(var sheet in sheets) {
            text.AppendLine("WORKSHEET "+sheet.FullName);
            foreach(var row in ReadXml(sheet).Descendants(ns+"row")) {
                foreach(var cell in row.Elements(ns+"c")) {
                    var value=cell.Element(ns+"v")?.Value??"";var type=(string?)cell.Attribute("t");
                    if(type=="s") { if(!int.TryParse(value,out var i)||i<0||i>=strings.Length)throw new InvalidDataException();value=strings[i]; }
                    else if(type=="inlineStr")value=string.Concat(cell.Descendants(ns+"t").Select(t=>t.Value));
                    else if(int.TryParse((string?)cell.Attribute("s"),out var s)&&s>=0&&s<dateStyles.Length&&dateStyles[s]&&double.TryParse(value,System.Globalization.NumberStyles.Float,System.Globalization.CultureInfo.InvariantCulture,out var serial)) {
                        value=DateTime.FromOADate(serial+(date1904?1462:0)).ToString("yyyy-MM-dd");
                    }
                    if(value.Length>10000)throw new InvalidDataException();
                    if(value.Length>0)text.Append((string?)cell.Attribute("r")).Append(':').Append(JsonSerializer.Serialize(value)).Append(" | ");
                    if(text.Length>500000)throw new InvalidDataException();
                }
                text.AppendLine();
            }
        }
        return text.ToString();
    }
}
