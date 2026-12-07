using System;
using System.Collections.Generic;

namespace PlusWebApi.Models;

public partial class VProfitMwt
{
    public string FTbname { get; set; } = null!;

    public int FTbid { get; set; }

    public double? FMcbm { get; set; }

    public double? FMcbmp { get; set; }
}
