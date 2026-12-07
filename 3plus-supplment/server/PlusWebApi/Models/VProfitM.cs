using System;
using System.Collections.Generic;

namespace PlusWebApi.Models;

public partial class VProfitM
{
    public string FTbname { get; set; } = null!;

    public int FTbid { get; set; }

    public string FCurrency { get; set; } = null!;

    public double? FMar { get; set; }

    public double? FMap { get; set; }

    public double? FMmCrDr { get; set; }

    public double? FMmCrDrP { get; set; }

    public double? FMasterTotal { get; set; }
}
