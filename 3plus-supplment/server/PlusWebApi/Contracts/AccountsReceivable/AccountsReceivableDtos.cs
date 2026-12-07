using System.ComponentModel.DataAnnotations;

namespace PlusWebApi.Contracts.AccountsReceivable;

public sealed record AccountsReceivableInvoiceDto(
    int Id,
    string SourceTable,
    int SourceId,
    int BillToCompanyId,
    string BillToCompanyName,
    int ShipToCompanyId,
    string InvoiceNumber,
    DateTime? InvoiceDate,
    DateTime? PostDate,
    DateTime? DueDate,
    double InvoiceAmount,
    double PaidAmount,
    double Balance,
    string Currency,
    int Terms,
    string CheckNumber,
    DateTime? PaidDate,
    string CustomerReference,
    int LineCount,
    int PaymentAllocationCount,
    int JournalCount,
    string CreatedBy);

public sealed class AccountsReceivableInvoiceRequest
{
    [MaxLength(20)]
    public string? SourceTable { get; init; }

    [Range(0, int.MaxValue)]
    public int SourceId { get; init; }

    [Range(0, int.MaxValue)]
    public int BillToCompanyId { get; init; }

    [Range(0, int.MaxValue)]
    public int ShipToCompanyId { get; init; }

    [Required, MaxLength(20)]
    public string InvoiceNumber { get; init; } = string.Empty;

    public DateTime? InvoiceDate { get; init; }

    public DateTime? PostDate { get; init; }

    public DateTime? DueDate { get; init; }

    public double InvoiceAmount { get; init; }

    [Range(0, double.MaxValue)]
    public double PaidAmount { get; init; }

    [Required, StringLength(3, MinimumLength = 3)]
    public string Currency { get; init; } = "USD";

    [Range(0, int.MaxValue)]
    public int Terms { get; init; }

    [MaxLength(20)]
    public string? CheckNumber { get; init; }

    public DateTime? PaidDate { get; init; }

    [MaxLength(100)]
    public string? CustomerReference { get; init; }

    [Range(0, double.MaxValue)]
    public double DefaultExchangeRate { get; init; } = 1;

    public bool IsPrimary { get; init; }

    [Range(0, int.MaxValue)]
    public int MultiNameId { get; init; }

    [MaxLength(10)]
    public string? Operator { get; init; }
}

public sealed record AccountsReceivableInvoiceLineDto(
    int Id,
    int InvoiceId,
    string SourceTable,
    int SourceId,
    string BillingCode,
    string Description,
    double Rate,
    double Quantity,
    double Amount,
    int JournalLineCount);

public sealed class AccountsReceivableInvoiceLineRequest
{
    [MaxLength(20)]
    public string? SourceTable { get; init; }

    [Range(0, int.MaxValue)]
    public int SourceId { get; init; }

    [Required, MaxLength(20)]
    public string BillingCode { get; init; } = string.Empty;

    [MaxLength(100)]
    public string? Description { get; init; }

    public double Rate { get; init; }

    public double Quantity { get; init; } = 1;

    public double Amount { get; init; }
}
