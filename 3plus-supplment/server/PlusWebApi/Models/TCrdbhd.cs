using System;
using System.Collections.Generic;

namespace PlusWebApi.Models;

public partial class TCrdbhd
{
    public int FId { get; set; }

    public string FTbname { get; set; } = null!;

    public int FTbid { get; set; }

    public int FAgent { get; set; }

    public DateTime? FPostDate { get; set; }

    public string FSettled { get; set; } = null!;

    public string FCurrency { get; set; } = null!;

    public string FCrDbNo { get; set; } = null!;

    public DateTime? FInvoiceDate { get; set; }

    public int FTerms { get; set; }

    public DateTime? FDueDate { get; set; }

    public double FTotal { get; set; }

    public double FPaidAmt { get; set; }

    public string FCheckNo { get; set; } = null!;

    public DateTime? FPaidDate { get; set; }

    public double FProfitShare { get; set; }

    public string FNotShow { get; set; } = null!;

    public string FU1id { get; set; } = null!;

    public DateTime? FU1date { get; set; }

    public string FU2id { get; set; } = null!;

    public DateTime? FU2date { get; set; }

    public int FMultiNameId { get; set; }

    public string FYourRef { get; set; } = null!;

    public string FBranchdb { get; set; } = null!;

    public int FBranchcrdbid { get; set; }

    public Guid Rowguid { get; set; }
}
