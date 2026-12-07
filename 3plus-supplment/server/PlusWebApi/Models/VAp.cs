using System;
using System.Collections.Generic;

namespace PlusWebApi.Models;

public partial class VAp
{
    public DateTime? FPostDate { get; set; }

    public string? FType { get; set; }

    public string? FBranch { get; set; }

    public string? FRefNo { get; set; }

    public string? FBlno { get; set; }

    public string? FEhblno { get; set; }

    public string? FSrefno { get; set; }

    public string? FPayTo { get; set; }

    public string FDescript { get; set; } = null!;

    public string FCurrency { get; set; } = null!;

    public string FInvoiceNo { get; set; } = null!;

    public DateTime? FDueDate { get; set; }

    public double FInvoiceAmt { get; set; }

    public double FPaidAmt { get; set; }

    public int FId { get; set; }
}
