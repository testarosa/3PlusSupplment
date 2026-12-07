using System;
using System.Collections.Generic;

namespace PlusWebApi.Models;

public partial class VNewcrdb
{
    public DateTime? FPostDate { get; set; }

    public string? FType { get; set; }

    public DateTime? FInvoicedate { get; set; }

    public string FU1id { get; set; } = null!;

    public DateTime? FEta { get; set; }

    public DateTime? FEtd { get; set; }

    public string? FBranch { get; set; }

    public string? FRefNo { get; set; }

    public string? FBlno { get; set; }

    public string? FEhblno { get; set; }

    public string? FSrefno { get; set; }

    public string? FAgent { get; set; }

    public string FCurrency { get; set; } = null!;

    public string FYourref { get; set; } = null!;

    public string FCrdbno { get; set; } = null!;

    public double FTotal { get; set; }

    public double FPaidAmt { get; set; }

    public string FSettled { get; set; } = null!;

    public int FId { get; set; }
}
