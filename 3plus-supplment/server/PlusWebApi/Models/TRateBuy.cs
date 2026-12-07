using System;
using System.Collections.Generic;

namespace PlusWebApi.Models;

public partial class TRateBuy
{
    public int FId { get; set; }

    public int FCarrierId { get; set; }

    public string FAirOcean { get; set; } = null!;

    public string FCarrierName { get; set; } = null!;

    public string FCarrierCode { get; set; } = null!;

    public string FGroupCode { get; set; } = null!;

    public string FOriginCode { get; set; } = null!;

    public string FDestCode { get; set; } = null!;

    public string FTransCode { get; set; } = null!;

    public string FRouting { get; set; } = null!;

    public string FTransit { get; set; } = null!;

    public string FNote { get; set; } = null!;

    public string FSpotRate { get; set; } = null!;

    public string FSpotNo { get; set; } = null!;

    public DateTime? FEffective { get; set; }

    public DateTime? FExpire { get; set; }

    public string FSizeUnit { get; set; } = null!;

    public string FCurrency { get; set; } = null!;

    public string FSize0 { get; set; } = null!;

    public double FBrate0 { get; set; }

    public string FSize1 { get; set; } = null!;

    public double FBrate1 { get; set; }

    public string FSize2 { get; set; } = null!;

    public double FBrate2 { get; set; }

    public string FSize3 { get; set; } = null!;

    public double FBrate3 { get; set; }

    public string FSize4 { get; set; } = null!;

    public double FBrate4 { get; set; }

    public string FSize5 { get; set; } = null!;

    public double FBrate5 { get; set; }

    public string FSize6 { get; set; } = null!;

    public double FBrate6 { get; set; }

    public string FSize7 { get; set; } = null!;

    public double FBrate7 { get; set; }

    public string FSize8 { get; set; } = null!;

    public double FBrate8 { get; set; }

    public string FUser { get; set; } = null!;

    public DateTime? FDate { get; set; }

    public Guid Rowguid { get; set; }
}
