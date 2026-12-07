using System;
using System.Collections.Generic;

namespace PlusWebApi.Models;

public partial class TOohquodetail
{
    public int FId { get; set; }

    public int FQuoteHdid { get; set; }

    public string FMode { get; set; } = null!;

    public string FTt { get; set; } = null!;

    public string FCarrier { get; set; } = null!;

    public string FCarQuote { get; set; } = null!;

    public string FChargeDesc { get; set; } = null!;

    public string FUnit { get; set; } = null!;

    public double FQty { get; set; }

    public double FBuying { get; set; }

    public double FSelling { get; set; }

    public int FSeq { get; set; }

    public Guid Rowguid { get; set; }
}
