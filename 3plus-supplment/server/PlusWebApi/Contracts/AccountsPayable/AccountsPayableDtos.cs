using System.ComponentModel.DataAnnotations;

namespace PlusWebApi.Contracts.AccountsPayable;

public sealed record AccountsPayableInvoiceDto(
    int Id,
    string SourceTable,
    int SourceId,
    int PayToCompanyId,
    string PayToCompanyName,
    string Description,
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
    bool IsInvoiced,
    bool IsBlocked,
    int LineCount,
    int PaymentAllocationCount,
    int JournalCount,
    string CreatedBy);

public sealed class AccountsPayableInvoiceRequest
{
    [MaxLength(20)] public string? SourceTable { get; init; }
    [Range(0, int.MaxValue)] public int SourceId { get; init; }
    [Range(0, int.MaxValue)] public int PayToCompanyId { get; init; }
    [MaxLength(100)] public string? Description { get; init; }
    [Required, MaxLength(25)] public string InvoiceNumber { get; init; } = string.Empty;
    public DateTime? InvoiceDate { get; init; }
    public DateTime? PostDate { get; init; }
    public DateTime? DueDate { get; set; }
    [Range(0, double.MaxValue)] public double InvoiceAmount { get; init; }
    [Range(0, double.MaxValue)] public double PaidAmount { get; init; }
    [Required, StringLength(3, MinimumLength = 3)] public string Currency { get; init; } = "USD";
    [Range(0, int.MaxValue)] public int Terms { get; init; }
    [MaxLength(20)] public string? CheckNumber { get; init; }
    public DateTime? PaidDate { get; init; }
    public bool IsInvoiced { get; init; }
    public bool IsPrimary { get; init; }
    public bool IsBlocked { get; init; }
    [Range(0, int.MaxValue)] public int ContainerId { get; init; }
    [MaxLength(10)] public string? Operator { get; init; }
}

public sealed record AccountsPayableInvoiceLineDto(
    int Id,
    int InvoiceId,
    string SourceTable,
    int SourceId,
    string BillingCode,
    string Description,
    double Amount,
    double ExpenseAmount,
    DateTime? PostDate,
    int JournalLineCount);

public sealed class AccountsPayableInvoiceLineRequest
{
    [MaxLength(20)] public string? SourceTable { get; init; }
    [Range(0, int.MaxValue)] public int SourceId { get; init; }
    [Required, MaxLength(20)] public string BillingCode { get; init; } = string.Empty;
    [MaxLength(100)] public string? Description { get; init; }
    public double Amount { get; init; }
    public double ExpenseAmount { get; init; }
    public DateTime? PostDate { get; init; }
}

public sealed record AccountsPayableEditSnapshot(
    AccountsPayableInvoiceDto Invoice, AccountsPayableInvoiceLineDto[] Lines, string Revision, string? LockedReason);

public sealed class AccountsPayableShipmentInvoiceRequest
{
    [MaxLength(100)] public string? Description { get; init; }
    [Required, MaxLength(20)] public string SourceTable { get; init; } = "";
    [Range(1, int.MaxValue)] public int SourceId { get; init; }
    [Range(1, int.MaxValue)] public int PayToCompanyId { get; init; }
    [Required(AllowEmptyStrings = true), MaxLength(25)] public string InvoiceNumber { get; init; } = "";
    [Required] public DateOnly? InvoiceDate { get; init; }
    [Required] public DateOnly? PostDate { get; init; }
    public DateOnly? DueDate { get; set; }
    [Required, RegularExpression("^[A-Z]{3}$")] public string Currency { get; init; } = "";
    [Range(0, int.MaxValue)] public int Terms { get; init; }
    public bool IsInvoiced { get; init; }
    [Required, MinLength(1), MaxLength(500)] public AccountsPayableShipmentCharge[] Lines { get; init; } = [];
}

public sealed class AccountsPayableShipmentCharge
{
    [Required, MaxLength(20)] public string BillingCode { get; init; } = "";
    [Required, MaxLength(100)] public string Description { get; init; } = "";
    [Required] public decimal? Amount { get; init; }
    [Required] public DateOnly? PostDate { get; init; }
}

public sealed class AccountsPayableEditRequest
{
    [Required, StringLength(64, MinimumLength = 64)] public string Revision { get; init; } = "";
    [Range(1, int.MaxValue)] public int? PayToCompanyId { get; init; }
    [Required, MaxLength(25)] public string InvoiceNumber { get; init; } = "";
    [MaxLength(100)] public string? Description { get; init; }
    public DateOnly? InvoiceDate { get; init; }
    public DateOnly? PostDate { get; init; }
    public DateOnly? DueDate { get; set; }
    [Range(0, int.MaxValue)] public int Terms { get; init; }
    public bool IsInvoiced { get; init; }
    [Required, MaxLength(500)] public AccountsPayableEditLine[] Lines { get; init; } = [];
}

public sealed class AccountsPayableEditLine
{
    [Range(1, int.MaxValue)] public int Id { get; init; }
    [MaxLength(20)] public string? BillingCode { get; init; }
    [MaxLength(100)] public string? Description { get; init; }
    [Required] public decimal? Amount { get; init; }
    public DateOnly? PostDate { get; init; }
}
