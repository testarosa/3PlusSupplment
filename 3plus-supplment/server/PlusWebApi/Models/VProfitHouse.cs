using System;
using System.Collections.Generic;

namespace PlusWebApi.Models;

public partial class VProfitHouse
{
    public string FTbname { get; set; } = null!;

    public int FTbid { get; set; }

    public string FCurrency { get; set; } = null!;

    public double? FAr { get; set; }

    public double? FArpaid { get; set; }

    public double? FAp { get; set; }

    public double? FCrDr { get; set; }

    public double? FCrDrP { get; set; }

    public double? FMhshare { get; set; }

    public double? FHouseTotal { get; set; }
}
