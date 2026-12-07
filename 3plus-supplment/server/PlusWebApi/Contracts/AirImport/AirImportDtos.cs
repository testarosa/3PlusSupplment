using System.ComponentModel.DataAnnotations;

namespace PlusWebApi.Contracts.AirImport;

public sealed record AirImportMasterDto(
    int Id,
    string ReferenceNumber,
    string MasterAirWaybillNumber,
    string ManifestNumber,
    int CarrierId,
    int AgentId,
    string AgentReferenceNumber,
    string FlightNumber,
    DateTime? Eta,
    DateTime? Etd,
    string LoadingPortCode,
    string LoadingPort,
    string DischargePortCode,
    string DischargePort,
    int Packages,
    double GrossWeight,
    double ChargeableWeight,
    string Currency,
    string Branch,
    string Operator,
    bool IsClosed,
    int HouseCount,
    int ChargeCount);

public sealed class AirImportMasterRequest
{
    [Required, MaxLength(20)]
    public string ReferenceNumber { get; init; } = string.Empty;

    [MaxLength(12)]
    public string? MasterAirWaybillNumber { get; init; }

    [MaxLength(12)]
    public string? SubMasterAirWaybillNumber { get; init; }

    [MaxLength(12)]
    public string? ManifestNumber { get; init; }

    [Range(0, int.MaxValue)]
    public int CarrierId { get; init; }

    [Range(0, int.MaxValue)]
    public int AgentId { get; init; }

    [MaxLength(30)]
    public string? AgentReferenceNumber { get; init; }

    [MaxLength(15)]
    public string? FlightNumber { get; init; }

    public DateTime? Eta { get; init; }

    public DateTime? Etd { get; init; }

    [MaxLength(3)]
    public string? LoadingPortCode { get; init; }

    [MaxLength(50)]
    public string? LoadingPort { get; init; }

    [MaxLength(3)]
    public string? DischargePortCode { get; init; }

    [MaxLength(50)]
    public string? DischargePort { get; init; }

    [Range(0, int.MaxValue)]
    public int Packages { get; init; }

    [Range(0, double.MaxValue)]
    public double GrossWeight { get; init; }

    [Range(0, double.MaxValue)]
    public double ChargeableWeight { get; init; }

    [MaxLength(10)]
    public string? Currency { get; init; }

    [MaxLength(3)]
    public string? Branch { get; init; }

    [MaxLength(10)]
    public string? Operator { get; init; }

    public bool IsClosed { get; init; }
}

public sealed record AirImportHouseDto(
    int Id,
    int MasterId,
    string HouseAirWaybillNumber,
    int AgentId,
    int CustomerId,
    int ShipperId,
    string ShipperName,
    int ConsigneeId,
    string ConsigneeName,
    int NotifyPartyId,
    string NotifyPartyName,
    string Commodity,
    double Packages,
    string PackageUnit,
    double GrossWeight,
    double ChargeableWeight,
    string FinalDestination,
    DateTime? FinalEta,
    DateTime? PickupDate,
    string Operator,
    bool IsClosed,
    int ChargeCount,
    int PurchaseOrderCount);

public sealed class AirImportHouseRequest
{
    [Required, MaxLength(25)]
    public string HouseAirWaybillNumber { get; init; } = string.Empty;

    [Range(0, int.MaxValue)]
    public int AgentId { get; init; }

    [MaxLength(30)]
    public string? AgentReferenceNumber { get; init; }

    [Range(0, int.MaxValue)]
    public int CustomerId { get; init; }

    [MaxLength(30)]
    public string? CustomerReferenceNumber { get; init; }

    [Range(0, int.MaxValue)]
    public int ShipperId { get; init; }

    [MaxLength(250)]
    public string? ShipperName { get; init; }

    [Range(0, int.MaxValue)]
    public int ConsigneeId { get; init; }

    [MaxLength(250)]
    public string? ConsigneeName { get; init; }

    [Range(0, int.MaxValue)]
    public int NotifyPartyId { get; init; }

    [MaxLength(250)]
    public string? NotifyPartyName { get; init; }

    [MaxLength(100)]
    public string? Commodity { get; init; }

    [Range(0, double.MaxValue)]
    public double Packages { get; init; }

    [MaxLength(10)]
    public string? PackageUnit { get; init; }

    [Range(0, double.MaxValue)]
    public double GrossWeight { get; init; }

    [Range(0, double.MaxValue)]
    public double ChargeableWeight { get; init; }

    [MaxLength(3)]
    public string? FinalDestinationCode { get; init; }

    [MaxLength(24)]
    public string? FinalDestination { get; init; }

    public DateTime? FinalEta { get; init; }

    public DateTime? PickupDate { get; init; }

    [MaxLength(10)]
    public string? Operator { get; init; }

    public bool IsClosed { get; init; }
}
