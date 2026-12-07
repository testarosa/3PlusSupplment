using System;
using System.Collections.Generic;

namespace PlusWebApi.Models;

public partial class TInvohd
{
    public int FId { get; set; }

    public string FTbname { get; set; } = null!;

    public int FTbid { get; set; }

    public int FBillTo { get; set; }

    public int FShipTo { get; set; }

    public DateTime? FPostDate { get; set; }

    public string FInvoiceNo { get; set; } = null!;

    public DateTime? FInvoiceDate { get; set; }

    public double FInvoiceAmt { get; set; }

    public string FCurrency { get; set; } = null!;

    public int FTerms { get; set; }

    public DateTime? FDueDate { get; set; }

    public double FPaidAmt { get; set; }

    public string FCheckNo { get; set; } = null!;

    public DateTime? FPaidDate { get; set; }

    public string FPrimary { get; set; } = null!;

    public double FDefaultRate { get; set; }

    public string FU1id { get; set; } = null!;

    public DateTime? FU1date { get; set; }

    public string FU2id { get; set; } = null!;

    public DateTime? FU2date { get; set; }

    public int FMultiNameId { get; set; }

    public string FYourRef { get; set; } = null!;

    public Guid Rowguid { get; set; }
}
