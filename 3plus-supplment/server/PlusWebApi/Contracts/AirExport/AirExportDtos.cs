using System.ComponentModel.DataAnnotations;

namespace PlusWebApi.Contracts.AirExport;

public sealed record AirExportMasterDto(
    int Id,
    string MasterAirWaybillNumber,
    string ReferenceNumber,
    DateTime? AirWaybillDate,
    int AgentId,
    DateTime? Eta,
    DateTime? Etd,
    DateTime? CutOffDate,
    string FlightNumber,
    string LoadingPortCode,
    string LoadingPort,
    string DischargePortCode,
    string DischargePort,
    string Commodity,
    int CarrierId,
    int Packages,
    double GrossWeight,
    double ChargeableWeight,
    string Branch,
    string Operator,
    bool IsClosed,
    int HouseCount);

public sealed class AirExportMasterRequest
{
    [MaxLength(12)]
    public string? MasterAirWaybillNumber { get; init; }

    [Required, MaxLength(20)]
    public string ReferenceNumber { get; init; } = string.Empty;

    public DateTime? AirWaybillDate { get; init; }

    [Range(0, int.MaxValue)]
    public int AgentId { get; init; }

    public DateTime? Eta { get; init; }

    public DateTime? Etd { get; init; }

    public DateTime? CutOffDate { get; init; }

    [MaxLength(1)]
    public string? BillOfLadingType { get; init; }

    [Range(0, int.MaxValue)]
    public int ShipperId { get; init; }

    [MaxLength(15)]
    public string? FlightNumber { get; init; }

    [MaxLength(3)]
    public string? LoadingPortCode { get; init; }

    [MaxLength(50)]
    public string? LoadingPort { get; init; }

    [MaxLength(3)]
    public string? DischargePortCode { get; init; }

    [MaxLength(50)]
    public string? DischargePort { get; init; }

    [MaxLength(100)]
    public string? Commodity { get; init; }

    [Range(0, int.MaxValue)]
    public int CarrierId { get; init; }

    [Range(0, int.MaxValue)]
    public int IssuingCarrierId { get; init; }

    [Range(0, int.MaxValue)]
    public int Packages { get; init; }

    [Range(0, double.MaxValue)]
    public double GrossWeight { get; init; }

    [Range(0, double.MaxValue)]
    public double ChargeableWeight { get; init; }

    [MaxLength(3)]
    public string? Branch { get; init; }

    [MaxLength(10)]
    public string? Operator { get; init; }

    public bool IsClosed { get; init; }
}

public sealed record AirExportHouseDto(
    int Id,
    int MasterId,
    string HouseAirWaybillNumber,
    DateTime? AirWaybillDate,
    int AgentId,
    int CustomerId,
    int ShipperId,
    string ShipperName,
    int ConsigneeId,
    string ConsigneeName,
    int NotifyPartyId,
    string NotifyPartyName,
    string ExportReferenceNumber,
    string Commodity,
    int Packages,
    string PackageUnit,
    double GrossWeight,
    double ChargeableWeight,
    string LoadingPort,
    string DischargePort,
    string Operator,
    bool IsClosed,
    int ChargeCount,
    int AdditionalChargeCount,
    int PurchaseOrderCount);

public sealed class AirExportHouseRequest
{
    [Required, MaxLength(15)]
    public string HouseAirWaybillNumber { get; init; } = string.Empty;

    public DateTime? AirWaybillDate { get; init; }

    [MaxLength(1)]
    public string? BillOfLadingType { get; init; }

    [Range(0, int.MaxValue)]
    public int AgentId { get; init; }

    [Range(0, int.MaxValue)]
    public int CustomerId { get; init; }

    [MaxLength(100)]
    public string? ExportReferenceNumber { get; init; }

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

    [Range(0, int.MaxValue)]
    public int Packages { get; init; }

    [MaxLength(10)]
    public string? PackageUnit { get; init; }

    [Range(0, double.MaxValue)]
    public double GrossWeight { get; init; }

    [Range(0, double.MaxValue)]
    public double ChargeableWeight { get; init; }

    [MaxLength(50)]
    public string? LoadingPort { get; init; }

    [MaxLength(50)]
    public string? DischargePort { get; init; }

    [MaxLength(10)]
    public string? Operator { get; init; }

    public bool IsClosed { get; init; }
}
