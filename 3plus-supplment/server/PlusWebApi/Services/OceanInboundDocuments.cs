using System.Globalization;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using PlusWebApi.Contracts.OceanInbound;
using PlusWebApi.Data;
using PlusWebApi.Models;

namespace PlusWebApi.Services;

public sealed class InboundValidationException(string message) : Exception(message);
public sealed class InboundGraph
{
    public TOimmain Master { get; set; } = new();
    public List<TOihmain> Houses { get; set; } = [];
    public List<TOimcontainer> Containers { get; set; } = [];
    public List<TOimacct> Charges { get; set; } = [];
    public List<TOihcontainer> Allocations { get; set; } = [];
    public List<TOihacct> HouseCharges { get; set; } = [];
    public List<TOihpono> Goods { get; set; } = [];
}

public sealed class OceanInboundDocuments(PlusDbContext db)
{
    public async Task<InboundGraph?> Load(int id, bool tracked, CancellationToken token)
    {
        IQueryable<T> Query<T>() where T:class => tracked ? db.Set<T>() : db.Set<T>().AsNoTracking();
        var master = await Query<TOimmain>().SingleOrDefaultAsync(row => row.FId == id, token);
        if (master is null) return null;
        var houses = Query<TOihmain>().Where(row => row.FOimblid == id);
        var graph = new InboundGraph {
            Master = master, Houses = await houses.OrderBy(row => row.FId).ToListAsync(token),
            Containers = await Query<TOimcontainer>().Where(row => row.FOimblid == id).OrderBy(row=>row.FId).ToListAsync(token),
            Charges = await Query<TOimacct>().Where(row => row.FOimblid == id).OrderBy(row=>row.FId).ToListAsync(token),
            Allocations = await Query<TOihcontainer>().Where(row => houses.Any(house=>house.FId==row.FOihblid)).OrderBy(row=>row.FId).ToListAsync(token),
            HouseCharges = await Query<TOihacct>().Where(row => houses.Any(house=>house.FId==row.FOihblid)).OrderBy(row=>row.FId).ToListAsync(token),
            Goods = await Query<TOihpono>().Where(row => houses.Any(house=>house.FId==row.FOihblid)).OrderBy(row=>row.FId).ToListAsync(token),
        };
        if (graph.Houses.Count > 200 || graph.Containers.Count > 300 || graph.Goods.Count + graph.HouseCharges.Count + graph.Allocations.Count > 5000)
            throw new InboundValidationException("This shipment exceeds the workspace size limit. Narrow the shipment in PLUS before editing it here.");
        return graph;
    }

    public static string Revision(InboundGraph graph) => Convert.ToHexString(SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(graph)));
    public object Schema() => OceanInboundSchema.Tables.ToDictionary(pair=>pair.Key,pair=>pair.Value.Fields.Select(field=>new {
        field.Name, field.Label, field.Kind, field.Section, field.Required, field.ReadOnly,
        companion=field.CompanionName, field.Choices, maxLength=db.Model.FindEntityType(pair.Value.Type)?.FindProperty(field.Property)?.GetMaxLength(),
        companionMaxLength=field.Companion is null?null:db.Model.FindEntityType(pair.Value.Type)?.FindProperty(field.Companion)?.GetMaxLength(),
    }).ToArray());
    public static Dictionary<string,JsonElement> Pick(object entity, InboundField[] fields)
    {
        var names=fields.Select(field=>field.Property).Concat(fields.Where(field=>field.Companion is not null).Select(field=>field.Companion!)).Distinct();
        return names.ToDictionary(JsonNamingPolicy.CamelCase.ConvertName,name=>JsonSerializer.SerializeToElement(entity.GetType().GetProperty(name)!.GetValue(entity)));
    }
    private static InboundRow Row(object entity, InboundField[] fields, string prefix, string? containerKey=null) => new() {
        Id=(int)entity.GetType().GetProperty("FId")!.GetValue(entity)!, Key=prefix+entity.GetType().GetProperty("FId")!.GetValue(entity),
        ContainerKey=containerKey, Fields=Pick(entity,fields),
    };
    public async Task<InboundDocument> Snapshot(InboundGraph graph, CancellationToken token)
    {
        var result=new InboundDocument {
            Revision=Revision(graph), Master=Row(graph.Master,OceanInboundSchema.Master,"m"),
            Containers=graph.Containers.Select(row=>Row(row,OceanInboundSchema.Container,"c")).ToList(),
            Charges=graph.Charges.Select(row=>Row(row,OceanInboundSchema.MasterCharge,"mc")).ToList(),
            Houses=graph.Houses.Select(house=>new InboundHouse {
                Id=house.FId, Key="h"+house.FId, Fields=Pick(house,OceanInboundSchema.House),
                Containers=graph.Allocations.Where(row=>row.FOihblid==house.FId).Select(row=>Row(row,OceanInboundSchema.Allocation,"a", "c"+row.FOimcntId)).ToList(),
                Charges=graph.HouseCharges.Where(row=>row.FOihblid==house.FId).Select(row=>Row(row,OceanInboundSchema.HouseCharge,"hc")).ToList(),
                Goods=graph.Goods.Where(row=>row.FOihblid==house.FId).Select(row=>Row(row,OceanInboundSchema.Goods,"g", row.FCntrlinkId>0?"c"+row.FCntrlinkId:null)).ToList(),
            }).ToList(),
        };
        var companyIds=new HashSet<int>();
        CollectCompanies(result.Master,OceanInboundSchema.Master,companyIds);
        foreach(var house in result.Houses)CollectCompanies(house,OceanInboundSchema.House,companyIds);
        if(companyIds.Count>0){
            var companies=await db.TCompanies.AsNoTracking().Where(company=>companyIds.Contains(company.FId))
                .Select(company=>new {company.FId,company.FSname,company.FBondNo}).ToListAsync(token);
            result.Companies=companies.ToDictionary(company=>company.FId,company=>company.FSname);
            result.BondNumbers=companies.ToDictionary(company=>company.FId,company=>company.FBondNo);
        }
        result.ReportNames=await db.TCodedata.AsNoTracking().OrderBy(company=>company.FId).Take(100).ToDictionaryAsync(company=>company.FId,company=>company.FName,token);
        if(!string.IsNullOrWhiteSpace(graph.Master.FBranch))
            result.PrintIssuer=await db.TCodebranches.AsNoTracking().Where(branch=>branch.FBranch==graph.Master.FBranch)
                .OrderBy(branch=>branch.FId).Select(branch=>new InboundPrintIssuer(branch.FName,branch.FAddress,branch.FPhone,branch.FFax)).FirstOrDefaultAsync(token);
        return result;
    }
    private static void CollectCompanies(InboundRow row, InboundField[] fields, HashSet<int> ids)
    {
        foreach(var field in fields.Where(field=>field.Kind=="company"))if(row.Fields.TryGetValue(field.Name,out var value)&&value.TryGetInt32(out var id)&&id>0)ids.Add(id);
    }
    public static T New<T>() where T:class,new()
    {
        var entity=new T();
        foreach(var property in typeof(T).GetProperties().Where(property=>property.CanWrite)) {
            if(property.PropertyType==typeof(string))property.SetValue(entity,"");
            if(property.Name=="Rowguid")property.SetValue(entity,Guid.NewGuid());
        }
        return entity;
    }

    public static void ValidateShape(InboundDocument request, InboundGraph? existing)
    {
        if(request.Master is null || request.Containers is null || request.Charges is null || request.Houses is null || request.Houses.Any(house=>house is null||house.Containers is null||house.Charges is null||house.Goods is null))
            throw new InboundValidationException("Send a complete shipment, including its house bills and detail rows.");
        if(request.Houses.Count>200||request.Containers.Count>300||request.Charges.Count>500||request.Houses.Sum(house=>house.Containers.Count+house.Charges.Count+house.Goods.Count)>5000)
            throw new InboundValidationException("Use at most 200 house bills, 300 master containers and 5,000 house detail rows.");
        ValidateRows([request.Master],existing is null?[]:[existing.Master.FId],"Master");
        ValidateRows(request.Containers,existing?.Containers.Select(row=>row.FId)??[],"Master containers");
        ValidateRows(request.Charges,existing?.Charges.Select(row=>row.FId)??[],"Master charges");
        ValidateRows(request.Houses,existing?.Houses.Select(row=>row.FId)??[],"House bills");
        if(existing is not null&&existing.Houses.Any(house=>!request.Houses.Any(row=>row.Id==house.FId)))
            throw new InboundValidationException("Existing house bills cannot be deleted from this workspace. Keep them in the shipment.");
        var containers=request.Containers.Select(row=>row.Key).ToHashSet(StringComparer.Ordinal);
        foreach(var house in request.Houses) {
            ValidateRows(house.Containers,existing?.Allocations.Where(row=>row.FOihblid==house.Id).Select(row=>row.FId)??[],"House container allocations");
            ValidateRows(house.Charges,existing?.HouseCharges.Where(row=>row.FOihblid==house.Id).Select(row=>row.FId)??[],"House charges");
            ValidateRows(house.Goods,existing?.Goods.Where(row=>row.FOihblid==house.Id).Select(row=>row.FId)??[],"House goods");
            if(house.Containers.Any(row=>row.ContainerKey is null||!containers.Contains(row.ContainerKey))||house.Goods.Any(row=>!string.IsNullOrEmpty(row.ContainerKey)&&!containers.Contains(row.ContainerKey)))
                throw new InboundValidationException("Each house container or goods line must use a container belonging to this master B/L.");
            if(house.Containers.Select(row=>row.ContainerKey).Distinct().Count()!=house.Containers.Count)
                throw new InboundValidationException("Assign a master container only once to each house B/L.");
        }
        UniqueText(request.Houses,"fHblno","House B/L numbers");UniqueText(request.Containers,"fContainerNo","Container numbers");
    }
    private static void ValidateRows(IEnumerable<InboundRow> rows,IEnumerable<int> allowed,string label)
    {
        var list=rows.ToList();var owned=allowed.ToHashSet();
        if(list.Any(row=>row is null||row.Fields is null||string.IsNullOrWhiteSpace(row.Key)||row.Key.Length>80||row.Id<0||row.Id>0&&!owned.Contains(row.Id))||
           list.Select(row=>row.Key).Distinct().Count()!=list.Count||list.Where(row=>row.Id>0).Select(row=>row.Id).Distinct().Count()!=list.Count(row=>row.Id>0))
            throw new InboundValidationException($"{label} contain duplicate, invalid, or unrelated record IDs.");
    }
    private static void UniqueText(IEnumerable<InboundRow> rows,string field,string label)
    {
        var values=rows.Select(row=>row.Fields.TryGetValue(field,out var value)&&value.ValueKind==JsonValueKind.String?value.GetString()?.Trim():"").ToList();
        if(values.Any(string.IsNullOrWhiteSpace)||values.Distinct(StringComparer.OrdinalIgnoreCase).Count()!=values.Count)
            throw new InboundValidationException($"{label} must be supplied and unique within this shipment.");
    }

    private readonly HashSet<int> changedCompanies=[];
    private readonly List<(int Id,string Name,string Label)> selectedPorts=[];
    private readonly HashSet<int> changedReportNames=[];
    private readonly HashSet<string> changedCodes=new(StringComparer.OrdinalIgnoreCase);
    public void Apply(object entity,InboundRow row,InboundField[] fields)
    {
        // PLUS creates an empty goods row for each allocated container on a new house.
        var existingBlankGoodsDescription = row.Id > 0 && entity is TOihpono goods && string.IsNullOrWhiteSpace(goods.FDescription);
        var descriptors=fields.ToDictionary(field=>field.Name,StringComparer.Ordinal);
        foreach(var field in fields.Where(field=>field.Companion is not null))descriptors[field.CompanionName!]=new(field.Companion!,field.Label+" name","text",field.Section);
        foreach(var (name,input) in row.Fields) {
            if(!descriptors.TryGetValue(name,out var field))throw new InboundValidationException($"Unsupported field: {name}.");
            if(field.ReadOnly)continue;
            var property=entity.GetType().GetProperty(field.Property)!;var previous=property.GetValue(entity);var type=Nullable.GetUnderlyingType(property.PropertyType)??property.PropertyType;
            object? value;
            if(type==typeof(string)) {
                if(input.ValueKind is not(JsonValueKind.String or JsonValueKind.Null))throw new InboundValidationException($"{field.Label} must be text.");
                var text=input.ValueKind==JsonValueKind.Null?"":input.GetString()??"";if(field.Kind!="textarea")text=text.Trim();
                var length=db.Model.FindEntityType(entity.GetType())!.FindProperty(property.Name)!.GetMaxLength();
                if(length.HasValue&&text.Length>length)throw new InboundValidationException($"{field.Label} allows at most {length} characters.");
                if(field.Kind=="flag"&&!new[]{"","0","1","Y","N","T","F"}.Contains(text)&&!Equals(previous,text))throw new InboundValidationException($"{field.Label} has an invalid checkbox value.");
                if(field.Kind=="select"&&field.Choices is not null&&text!=""&&!field.Choices.Any(choice=>choice.Split('|')[0]==text)&&!Equals(previous,text))throw new InboundValidationException($"Choose a valid {field.Label.ToLowerInvariant()}.");
                value=text;
            }else if(type==typeof(DateTime)) {
                if(input.ValueKind==JsonValueKind.Null||input.ValueKind==JsonValueKind.String&&string.IsNullOrWhiteSpace(input.GetString()))value=null;
                else if(input.ValueKind==JsonValueKind.String&&DateTime.TryParse(input.GetString(),CultureInfo.InvariantCulture,DateTimeStyles.RoundtripKind,out var date)&&date>=new DateTime(1900,1,1)&&date<=new DateTime(2079,6,6,23,59,59))value=date;
                else throw new InboundValidationException($"{field.Label} needs a valid date from 1900 through June 6, 2079.");
            }else {
                var valid=input.ValueKind==JsonValueKind.Number&&input.TryGetDouble(out _);
                if(!valid)throw new InboundValidationException($"{field.Label} needs a number.");
                var number=input.GetDouble();
                if(!double.IsFinite(number)||Math.Abs(number)>1e12||(field.Kind!="money"&&number<0))throw new InboundValidationException($"{field.Label} has an invalid amount.");
                if(type==typeof(int)) {if(number>int.MaxValue||number<0||number!=Math.Truncate(number))throw new InboundValidationException($"{field.Label} needs a nonnegative whole number.");value=(int)number;}
                else value=number;
                if(field.Kind=="money"&&field.Property!="FUprice"&&Math.Abs(number*100-Math.Round(number*100))>.00001)throw new InboundValidationException($"{field.Label} allows two decimal places.");
            }
            property.SetValue(entity,value);
            if(field.Kind=="company"&&!Equals(previous,value)&&(int)value!>0)changedCompanies.Add((int)value!);
            if(field.Kind=="reportName"&&!Equals(previous,value)&&(int)value!>0)changedReportNames.Add((int)value!);
            if(field.Kind=="charge"&&!Equals(previous,value)&&!string.IsNullOrWhiteSpace(value as string))changedCodes.Add((string)value!);
        }
        foreach(var field in fields.Where(field=>field.Required)) {
            if(existingBlankGoodsDescription && field.Property==nameof(TOihpono.FDescription))continue;
            var value=entity.GetType().GetProperty(field.Property)!.GetValue(entity);
            if(value is null||value is string text&&string.IsNullOrWhiteSpace(text)||field.Kind=="company"&&(int)value<=0)throw new InboundValidationException($"{field.Label} is required.");
        }
        if(entity is TOimmain master&&(master.FProfitShare<0||master.FProfitShare>100))throw new InboundValidationException("Profit share must be from 0 to 100 percent.");
        if(entity is TOimmain bill) {
            foreach(var (portId,name,label) in new[]{(bill.FLcode,bill.FLoadingPort,"port of loading"),(bill.FDcode,bill.FDisCharge,"port of discharge"),(bill.FFcode,bill.FFinalDest,"final destination")})
                if(!string.IsNullOrWhiteSpace(name)){
                    if(portId<=0)throw new InboundValidationException($"Select a PLUS {label} from the lookup before saving.");
                    selectedPorts.Add((portId,name,label));
                }
        }
    }
    public async Task ValidateLookups(CancellationToken token)
    {
        if(selectedPorts.Count>0) {
            var ids=selectedPorts.Select(p=>p.Id).Distinct().ToList();
            var ports=await db.TCodeoceanports.AsNoTracking().Where(p=>ids.Contains(p.FId)).ToListAsync(token);
            foreach(var selected in selectedPorts)if(!ports.Any(p=>p.FId==selected.Id&&(OceanLocationMappings.Normalize(p.FPortName)==OceanLocationMappings.Normalize(selected.Name)||OceanLocationMappings.Normalize(p.FCode)==OceanLocationMappings.Normalize(selected.Name))))
                throw new InboundValidationException($"The selected {selected.Label} does not match PLUS. Search and select it again.");
        }
        if(changedCompanies.Count>0&&await db.TCompanies.CountAsync(company=>changedCompanies.Contains(company.FId),token)!=changedCompanies.Count)
            throw new InboundValidationException("One or more selected companies no longer exist in PLUS. Search and select them again.");
        if(changedReportNames.Count>0&&await db.TCodedata.CountAsync(company=>changedReportNames.Contains(company.FId),token)!=changedReportNames.Count)
            throw new InboundValidationException("Select a valid PLUS company name for the report.");
        foreach(var code in changedCodes)if(!await db.TCodecharges.AnyAsync(charge=>charge.FCode==code,token))
            throw new InboundValidationException($"Billing code {code} was not found in PLUS.");
    }
    public static bool Flag(string? value)=>value is "1" or "Y" or "T";
}
