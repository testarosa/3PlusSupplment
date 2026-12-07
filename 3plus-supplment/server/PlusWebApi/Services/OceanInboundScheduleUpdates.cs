using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using PlusWebApi.Models;

namespace PlusWebApi.Services;

public sealed record InboundScheduleRow(int Id, string Revision);
public sealed record InboundScheduleRequest(string Vessel, string Eta, string FinalEta, List<InboundScheduleRow> Shipments);
public sealed class InboundScheduleConflictException(string message) : Exception(message);

public static class OceanInboundScheduleUpdates
{
    public static string Revision(int id, string vessel, DateTime? eta, DateTime? finalEta, string actor, DateTime? updatedAt) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(JsonSerializer.Serialize(new {id,vessel,eta,finalEta,actor,updatedAt}))));
    public static string Revision(TOimmain master) => Revision(master.FId,master.FVessel,master.FEta,master.FFeta,master.FU2id,master.FU2date);

    public static void ValidateRequest(InboundScheduleRequest request)
    {
        if(string.IsNullOrWhiteSpace(request.Vessel)||request.Vessel.Length>100)
            throw new InboundValidationException("Choose one vessel for the selected shipments.");
        if(request.Shipments is null||request.Shipments.Count is <1 or >100||request.Shipments.Any(row=>row is null||row.Id<=0||string.IsNullOrEmpty(row.Revision))||request.Shipments.Select(row=>row.Id).Distinct().Count()!=request.Shipments.Count)
            throw new InboundValidationException("Select 1 to 100 distinct shipments from the list.");
        var eta=ParseDate(request.Eta,"ETA");var finalEta=ParseDate(request.FinalEta,"Final ETA");
        if(finalEta<eta)throw new InboundValidationException("Final ETA must be on or after ETA.");
    }
    private static DateTime ParseDate(string value,string label)
    {
        if(!DateTime.TryParseExact(value,"yyyy-MM-dd",CultureInfo.InvariantCulture,DateTimeStyles.None,out var date)||date<new DateTime(1900,1,1)||date>new DateTime(2079,6,6))
            throw new InboundValidationException($"{label} needs a valid date from 1900 through June 6, 2079.");
        return date;
    }
    public static void Apply(InboundScheduleRequest request,List<TOimmain> masters,string actor,DateTime now)
    {
        ValidateRequest(request);
        if(masters.Count!=request.Shipments.Count)throw new InboundScheduleConflictException("A selected shipment is no longer available. Reload the list.");
        var revisions=request.Shipments.ToDictionary(row=>row.Id,row=>row.Revision);
        foreach(var master in masters){
            if(!revisions.TryGetValue(master.FId,out var revision)||revision!=Revision(master))
                throw new InboundScheduleConflictException("A selected shipment changed in PLUS. Reload the list before updating dates.");
            if(!string.Equals(master.FVessel.Trim(),request.Vessel.Trim(),StringComparison.OrdinalIgnoreCase))
                throw new InboundScheduleConflictException("Selected shipments must belong to the same vessel. Reload the list.");
            if(OceanInboundDocuments.Flag(master.FFileClosed))
                throw new InboundScheduleConflictException("Closed shipments cannot be included in this update.");
        }
        // Validate the entire selection before changing any entity.
        var eta=ParseDate(request.Eta,"ETA");var finalEta=ParseDate(request.FinalEta,"Final ETA");
        foreach(var master in masters){master.FEta=eta;master.FFeta=finalEta;master.FU2id=actor;master.FU2date=now;}
    }
}
