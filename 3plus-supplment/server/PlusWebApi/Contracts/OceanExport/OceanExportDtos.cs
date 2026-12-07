using System.ComponentModel.DataAnnotations;

namespace PlusWebApi.Contracts.OceanExport;

public sealed record OceanExportMasterDto(
    int Id,
    string MasterBillNumber,
    string ReferenceNumber,
    string BookingNumber,
    int AgentId,
    DateTime? Eta,
    DateTime? Etd,
    DateTime? CutOffDate,
    string Vessel,
    string Voyage,
    int CarrierId,
    string LoadingPort,
    string DischargePort,
    string PlaceOfReceipt,
    string PlaceOfDelivery,
    string MoveType,
    string LoadType,
    string Branch,
    string Operator,
    bool IsClosed,
    int HouseCount,
    int ContainerCount,
    int ChargeCount);

public sealed class OceanExportMasterRequest
{
    [MaxLength(20)]
    public string? MasterBillNumber { get; init; }

    [Required, MaxLength(20)]
    public string ReferenceNumber { get; init; } = string.Empty;

    [MaxLength(20)]
    public string? SubMasterBillNumber { get; init; }

    [MaxLength(30)]
    public string? BookingNumber { get; init; }

    [Range(0, int.MaxValue)]
    public int AgentId { get; init; }

    public DateTime? Eta { get; init; }

    public DateTime? Etd { get; init; }

    public DateTime? CutOffDate { get; init; }

    [MaxLength(25)]
    public string? Vessel { get; init; }

    [MaxLength(10)]
    public string? Voyage { get; init; }

    [Range(0, int.MaxValue)]
    public int SteamshipLineId { get; init; }

    [Range(0, int.MaxValue)]
    public int CarrierId { get; init; }

    [Range(0, int.MaxValue)]
    public int LoadingPortId { get; init; }

    [MaxLength(50)]
    public string? LoadingPort { get; init; }

    [Range(0, int.MaxValue)]
    public int DischargePortId { get; init; }

    [MaxLength(50)]
    public string? DischargePort { get; init; }

    [MaxLength(25)]
    public string? PlaceOfReceipt { get; init; }

    [MaxLength(25)]
    public string? PlaceOfDelivery { get; init; }

    [MaxLength(15)]
    public string? MoveType { get; init; }

    [MaxLength(1)]
    public string? LoadType { get; init; }

    [MaxLength(30)]
    public string? BillOfLadingType { get; init; }

    [MaxLength(3)]
    public string? Branch { get; init; }

    [MaxLength(10)]
    public string? Operator { get; init; }

    public bool IsClosed { get; init; }
}

public sealed record OceanExportHouseDto(
    int Id,
    int MasterId,
    string HouseBillNumber,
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
    double CubicMeters,
    double Kilograms,
    double Pounds,
    string PlaceOfReceipt,
    string PlaceOfDelivery,
    string FinalDestination,
    DateTime? IssueDate,
    DateTime? OnboardDate,
    string MoveType,
    string Operator,
    bool IsClosed,
    int ContainerCount,
    int ChargeCount,
    int PurchaseOrderCount);

public sealed class OceanExportHouseRequest
{
    [Required, MaxLength(20)]
    public string HouseBillNumber { get; init; } = string.Empty;

    [Range(0, int.MaxValue)]
    public int CustomerId { get; init; }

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

    [Range(0, int.MaxValue)]
    public int AgentId { get; init; }

    [MaxLength(100)]
    public string? Commodity { get; init; }

    [Range(0, double.MaxValue)]
    public double Packages { get; init; }

    [MaxLength(10)]
    public string? PackageUnit { get; init; }

    [Range(0, double.MaxValue)]
    public double CubicMeters { get; init; }

    [Range(0, double.MaxValue)]
    public double Kilograms { get; init; }

    [Range(0, double.MaxValue)]
    public double Pounds { get; init; }

    [MaxLength(25)]
    public string? PlaceOfReceipt { get; init; }

    [MaxLength(40)]
    public string? PlaceOfDelivery { get; init; }

    [MaxLength(30)]
    public string? FinalDestination { get; init; }

    public DateTime? IssueDate { get; init; }

    public DateTime? OnboardDate { get; init; }

    [MaxLength(15)]
    public string? MoveType { get; init; }

    [MaxLength(1)]
    public string? LoadType { get; init; }

    [MaxLength(10)]
    public string? Operator { get; init; }

    public bool IsClosed { get; init; }
}
