using System;
using System.Collections.Generic;

namespace PlusWebApi.Models;

public partial class VInvo
{
    public DateTime? FPostDate { get; set; }

    public string? FType { get; set; }

    public string? FBranch { get; set; }

    public string? FRefNo { get; set; }

    public string? FBlno { get; set; }

    public string? FEhblno { get; set; }

    public string? FSrefno { get; set; }

    public string? Sman { get; set; }

    public string? FSname { get; set; }

    public string FCurrency { get; set; } = null!;

    public string FYourref { get; set; } = null!;

    public string FInvoiceNo { get; set; } = null!;

    public double FInvoiceAmt { get; set; }

    public double FPaidAmt { get; set; }

    public int FId { get; set; }
}
