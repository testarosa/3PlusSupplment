using System;
using System.Collections.Generic;

namespace PlusWebApi.Models;

public partial class VProfitHwt
{
    public int FMblid { get; set; }

    public int FTbid { get; set; }

    public string FMtbname { get; set; } = null!;

    public string FTbname { get; set; } = null!;

    public double? FHcbm { get; set; }

    public double? FHcbmp { get; set; }
}
