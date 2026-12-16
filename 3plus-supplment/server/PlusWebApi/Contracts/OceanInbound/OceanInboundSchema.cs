using System.Text.Json;
using PlusWebApi.Models;

namespace PlusWebApi.Contracts.OceanInbound;

public sealed record InboundField(string Property, string Label, string Kind, string Section,
    bool Required = false, bool ReadOnly = false, string? Companion = null, string[]? Choices = null)
{
    public string Name => JsonNamingPolicy.CamelCase.ConvertName(Property);
    public string? CompanionName => Companion is null ? null : JsonNamingPolicy.CamelCase.ConvertName(Companion);
}

public static class OceanInboundSchema
{
    private static InboundField F(string property, string label, string section, string kind = "text", bool required = false,
        bool readOnly = false, string? companion = null, params string[] choices) =>
        new(property, label, kind, section, required, readOnly, companion, choices.Length == 0 ? null : choices);

    public static readonly InboundField[] Master = [
        F("FRefNo", "Reference no.", "Master bill", readOnly:true), F("FMblno", "Master B/L no.", "Master bill", required:true),
        F("FAgent", "Agent", "Master bill", "company", true), F("FAgentRefNo", "Agent reference", "Master bill"),
        F("FSvccno", "Service contract no.", "Master bill"), F("FSmblno", "Sub-master B/L", "Master bill"),
        F("FMCommodity", "Commodity", "Master bill"), F("FCarrier", "B/L account carrier", "Master bill", "company"),
        F("FSteamShip", "Vessel carrier", "Routing & schedule", "company"), F("FVessel", "Vessel", "Routing & schedule"),
        F("FVoyage", "Voyage", "Routing & schedule"), F("FVesselFlag", "Vessel flag", "Routing & schedule"), F("FCountry", "Country", "Routing & schedule"),
        F("FLcode", "Loading port code", "Routing & schedule", "number"), F("FLoadingPort", "Port of loading", "Routing & schedule"), F("FEtd", "ETD", "Routing & schedule", "date"),
        F("FDcode", "Discharge port code", "Routing & schedule", "number"), F("FDisCharge", "Port of discharge", "Routing & schedule"), F("FEta", "ETA", "Routing & schedule", "date"),
        F("FFcode", "Delivery port code", "Routing & schedule", "number"), F("FFinalDest", "Place of delivery", "Routing & schedule"), F("FFeta", "Final ETA", "Routing & schedule", "date"),
        F("FFeederVessel", "Pre-carriage by", "Locations & operations"), F("FCylocation", "CY location", "Locations & operations", "company"),
        F("FCfslocation", "CFS location", "Locations & operations", "company"), F("FEmptyRtn", "Container return place", "Locations & operations", "company"),
        F("FLclfcl", "Load type", "Locations & operations", "select", choices:["F|FCL", "L|LCL / Other", "O|Consolidated"]),
        F("FMoveType", "Move type", "Locations & operations", "select", choices:["CY/CY|CY / CY", "CY/CFS|CY / CFS", "CFS/CY|CFS / CY", "CFS/CFS|CFS / CFS", "DOOR|Door"]),
        F("FProfitShare", "Profit share (%)", "Locations & operations", "number"), F("FEbl", "Electronic B/L", "Release & status", "flag"),
        F("FExpRls", "Express release", "Release & status", "flag"), F("FRlsdate", "Release date", "Release & status", "date"),
        F("FPostDate", "Post date", "Release & status", "date"), F("FFileClosed", "Closed", "Release & status", "flag"),
        F("FClosedBy", "Closed by", "Release & status", readOnly:true), F("FOfrtHold", "Ocean freight hold", "Release & status", "flag"),
        F("FOfrtCfrm", "Ocean freight confirmed", "Release & status", "flag"), F("FPierPass", "PierPass A/P", "Release & status", "flag"), F("FCtf", "CTF A/P", "Release & status", "flag"),
        F("FItclass", "I.T. / T&E class", "In-bond"), F("FItno", "I.T. no.", "In-bond"), F("FItplace", "I.T. place", "In-bond"), F("FItdate", "I.T. date", "In-bond", "date"),
        F("FBranch", "Branch", "Release & status", readOnly:true), F("FOperator", "Prepared by", "Release & status", readOnly:true),
    ];
    public static readonly InboundField[] House = [
        F("FHblno", "House B/L no.", "House bill", required:true), F("FShipmentid", "Shipment ID", "House bill"), F("FSono", "Shipping order no.", "House bill"),
        F("FAmsblno", "AMS B/L no.", "House bill"), F("FIsfno", "ISF no.", "House bill"), F("FSubMblSurFix", "Sub B/L suffix", "House bill"),
        F("FCustRefNo", "Customer reference", "House bill"), F("FProjectNo", "Project ID", "House bill"), F("FReceiptPlace", "Place of receipt", "House bill"),
        F("FCustomer", "Customer", "Parties", "company"), F("FBroker", "Customs broker", "Parties", "company", companion:"FBname"),
        F("FShipper", "Shipper", "Parties", "company", companion:"FSname"), F("FConsignee", "Consignee", "Parties", "company", companion:"FCname"),
        F("FNotify", "Notify party", "Parties", "company", companion:"FNname"),
        F("FCommodity", "Commodity", "Cargo"), F("FPkgs", "Packages", "Cargo", "number"), F("FPunit", "Package unit", "Cargo"),
        F("FKgs", "Gross weight (KGS)", "Cargo", "number"), F("FLbs", "Gross weight (LBS)", "Cargo", "number"), F("FCbm", "Volume (CBM)", "Cargo", "number"),
        F("FDoorDlvLocation", "Door delivery location", "Delivery"), F("FDoorDlvEta", "Door delivery ETA", "Delivery", "date"),
        F("FFcode", "Final destination code", "Delivery", "number"), F("FFinalDest", "Final destination", "Delivery"), F("FFeta", "Final ETA", "Delivery", "date"),
        F("FCfslocation", "Final warehouse / CFS", "Delivery", "company"), F("FAvialDate", "Available date", "Delivery", "date"),
        F("FLastFreeday", "Last free day", "Delivery", "date"), F("FGodate", "G.O. date", "Delivery", "date"), F("FPickupDate", "Pickup date", "Delivery", "date"),
        F("FDoorMove", "Door move", "Release & customs", "flag"), F("FCustomStatus", "Customs clearance", "Release & customs"),
        F("FNomi", "Freight arrangement", "Release & customs", "select", choices:["|Free", "N|Nominated", "C|Co-load"]),
        F("FClearDate", "Customs release date", "Release & customs", "date"), F("FFdahold", "FDA hold", "Release & customs", "flag"), F("FFdarlsDate", "FDA release date", "Release & customs", "date"),
        F("FExpRls", "Express release", "Release & customs", "flag"), F("FMoveType", "Move type", "Release & customs", "text"),
        F("FOblcol", "Original B/L received", "Release & customs", "flag"), F("FObldate", "B/L received date", "Release & customs", "date"), F("FRor", "ROR", "Release & customs", "flag"),
        F("FRlsdate", "Release date", "Release & customs", "date"), F("FReleaseBy", "Released by", "Release & customs", readOnly:true),
        F("FFileClosed", "Closed", "Release & customs", "flag"), F("FClosedBy", "Closed by", "Release & customs", readOnly:true),
        F("FOperator", "Prepared by", "Release & customs", readOnly:true), F("FSmanId", "Salesperson", "Release & customs"),
        F("FItclass", "I.T. / T&E class", "Entry & in-bond"), F("FItdate", "I.T. date", "Entry & in-bond", "date"), F("FItno", "I.T. no.", "Entry & in-bond"),
        F("FItplace", "I.T. place", "Entry & in-bond"), F("FItcarrier", "Bond carrier", "Entry & in-bond", "company"), F("FItdestination", "Goods now at", "Entry & in-bond"),
        F("FTruckLoadno", "Truck load no.", "Entry & in-bond"), F("FForeignDest", "Foreign destination", "Entry & in-bond"), F("FForeignEta", "Foreign destination ETA", "Entry & in-bond", "date"),
        F("FMultiNameId", "Name on report", "Entry & in-bond", "reportName"),
        F("FMark", "Marks and numbers", "B/L body", "textarea"), F("FMarkPkg", "Number of packages", "B/L body", "textarea"),
        F("FDescription", "Description of goods", "B/L body", "textarea"), F("FMarkGross", "Gross weight", "B/L body", "textarea"), F("FMarkMeasure", "Measurement", "B/L body", "textarea"),
        F("FInvoiceto", "Bill to", "Accounting", "company"), F("FDefaultRate", "Exchange rate", "Accounting", "number"),
        F("FPmemo", "Public memo", "Memos", "textarea"), F("FImemo", "Internal memo", "Memos", "textarea"),
        F("FClearPort", "Customs clear port", "Other information"), F("FAmsStatus", "AMS status", "Other information"), F("FAmsDate", "AMS date", "Other information", "date"),
        F("FPrevItclass", "Previous I.T. class", "Previous I.T."), F("FPrevItno", "Previous I.T. no.", "Previous I.T."), F("FPrevItdate", "Previous I.T. date", "Previous I.T.", "date"), F("FPrevItport", "Previous I.T. port", "Previous I.T."),
    ];
    public static readonly InboundField[] Container = [
        F("FContainerNo", "Container no.", "", required:true), F("FConType", "Size / type", ""), F("FSealNo", "Seal no.", ""),
        F("FLastFreeDay", "Last free day", "", "date"), F("FGodate", "G.O. date", "", "date"), F("FPickupNo", "Pickup no.", ""),
        F("FPkgs", "Packages", "", "number"), F("FKgs", "KGS", "", "number"), F("FLbs", "LBS", "", "number"),
        F("FCarrierRls", "Carrier release", "", "date"), F("FCustomRls", "Customs release", "", "date"), F("FEmptyReturn", "Empty return", "", "date"),
    ];
    public static readonly InboundField[] Allocation = [F("FPkgs", "Packages", "", "number"), F("FKgs", "KGS", "", "number"), F("FLbs", "LBS", "", "number"), F("FCbm", "CBM", "", "number"), F("FCft", "CFT", "", "number")];
    public static readonly InboundField[] MasterCharge = [F("FChgCode", "Billing code", "", "charge",true), F("FDescription", "Description", "", required:true), F("FPrepaid", "Origin", "", "money"), F("FCollect", "Destination", "", "money"), F("FCarrierAp", "Carrier A/P", "", "flag")];
    public static readonly InboundField[] HouseCharge = [F("FChgCode", "Billing code", "", "charge",true), F("FDescription", "Description", "", required:true), F("FPreRevenue", "Origin revenue", "", "money"), F("FPreCost", "Origin cost", "", "money"), F("FColRevenue", "Destination revenue", "", "money"), F("FColCost", "Destination cost", "", "money"), F("FAgentShow", "Show agent", "", "flag")];
    public static readonly InboundField[] Goods = [F("FPono", "P.O. no.", ""), F("FSkuno", "SKU", ""), F("FHtscode", "HTS code", ""), F("FCoo", "Country", ""), F("FDescription", "Description", "", required:true), F("FShipQty", "Quantity", "", "number"), F("FShipUnit", "Unit", ""), F("FUprice", "Unit price", "", "money"), F("FKgs", "KGS", "", "number"), F("FCbm", "CBM", "", "number"), F("FItemno", "Item no.", ""), F("FStyleno", "Style no.", ""), F("FRemark", "Remark", "")];

    public static readonly Dictionary<string, (Type Type, InboundField[] Fields)> Tables = new() {
        ["master"]=(typeof(TOimmain),Master), ["house"]=(typeof(TOihmain),House), ["container"]=(typeof(TOimcontainer),Container),
        ["allocation"]=(typeof(TOihcontainer),Allocation), ["masterCharge"]=(typeof(TOimacct),MasterCharge),
        ["houseCharge"]=(typeof(TOihacct),HouseCharge), ["goods"]=(typeof(TOihpono),Goods),
    };
}

public class InboundRow
{
    public int Id { get; set; }
    public string Key { get; set; } = "";
    public string? ContainerKey { get; set; }
    public Dictionary<string, JsonElement> Fields { get; set; } = [];
}
public sealed class InboundHouse : InboundRow
{
    public List<InboundRow> Containers { get; set; } = [];
    public List<InboundRow> Charges { get; set; } = [];
    public List<InboundRow> Goods { get; set; } = [];
}
public sealed class InboundDocument
{
    public string? Revision { get; set; }
    public InboundRow Master { get; set; } = new();
    public List<InboundRow> Containers { get; set; } = [];
    public List<InboundRow> Charges { get; set; } = [];
    public List<InboundHouse> Houses { get; set; } = [];
    public Dictionary<int,string> Companies { get; set; } = [];
    public Dictionary<int,string> ReportNames { get; set; } = [];
    public Dictionary<int,string> BondNumbers { get; set; } = [];
    public InboundPrintIssuer? PrintIssuer { get; set; }
}
public sealed record InboundPrintIssuer(string Name, string Address, string Phone, string Fax);
