using System.ComponentModel.DataAnnotations;

namespace PlusWebApi.Contracts.CreditDebit;

public sealed record CreditDebitMemoDto(
    int Id,
    string SourceTable,
    int SourceId,
    int AgentCompanyId,
    string AgentCompanyName,
    string MemoNumber,
    DateTime? InvoiceDate,
    DateTime? PostDate,
    DateTime? DueDate,
    double Total,
    double PaidAmount,
    double Balance,
    double DebitAmount,
    double CreditAmount,
    string Currency,
    int Terms,
    bool IsSettled,
    string CheckNumber,
    DateTime? PaidDate,
    double ProfitShare,
    bool IsHidden,
    string CustomerReference,
    string BranchDatabase,
    int LineCount,
    int PaymentAllocationCount,
    int JournalCount,
    string CreatedBy);

public sealed class CreditDebitMemoRequest
{
    [MaxLength(20)] public string? SourceTable { get; init; }
    [Range(0, int.MaxValue)] public int SourceId { get; init; }
    [Range(0, int.MaxValue)] public int AgentCompanyId { get; init; }
    [Required, MaxLength(20)] public string MemoNumber { get; init; } = string.Empty;
    public DateTime? InvoiceDate { get; init; }
    public DateTime? PostDate { get; init; }
    public DateTime? DueDate { get; init; }
    public double Total { get; init; }
    [Range(0, double.MaxValue)] public double PaidAmount { get; init; }
    [Required, StringLength(3, MinimumLength = 3)] public string Currency { get; init; } = "USD";
    [Range(0, int.MaxValue)] public int Terms { get; init; }
    public bool IsSettled { get; init; }
    [MaxLength(20)] public string? CheckNumber { get; init; }
    public DateTime? PaidDate { get; init; }
    public double ProfitShare { get; init; }
    public bool IsHidden { get; init; }
    [Range(0, int.MaxValue)] public int MultiNameId { get; init; }
    [MaxLength(40)] public string? CustomerReference { get; init; }
    [MaxLength(16)] public string? BranchDatabase { get; init; }
    [Range(0, int.MaxValue)] public int BranchMemoId { get; init; }
    [MaxLength(10)] public string? Operator { get; init; }
}

public sealed record CreditDebitMemoLineDto(
    int Id,
    int MemoId,
    string SourceTable,
    int SourceId,
    string Code,
    string Description,
    double Revenue,
    double Cost,
    double Debit,
    double Credit,
    string PrepaidCollect,
    bool IsProfitShare,
    string ProfitShareField,
    int JournalLineCount);

public sealed class CreditDebitMemoLineRequest
{
    [MaxLength(20)] public string? SourceTable { get; init; }
    [Range(0, int.MaxValue)] public int SourceId { get; init; }
    [Required, MaxLength(10)] public string Code { get; init; } = string.Empty;
    [MaxLength(100)] public string? Description { get; init; }
    public double Revenue { get; init; }
    public double Cost { get; init; }
    public double Debit { get; init; }
    public double Credit { get; init; }
    [MaxLength(1)] public string? PrepaidCollect { get; init; }
    public bool IsProfitShare { get; init; }
    [MaxLength(1)] public string? ProfitShareField { get; init; }
}
