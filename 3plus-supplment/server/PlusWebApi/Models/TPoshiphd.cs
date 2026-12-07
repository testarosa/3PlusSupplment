using System;
using System.Collections.Generic;

namespace PlusWebApi.Models;

public partial class TPoshiphd
{
    public int FId { get; set; }

    public int FPohdid { get; set; }

    public string FDoNo { get; set; } = null!;

    public DateTime? FWhEtd { get; set; }

    public int FDelivery { get; set; }

    public DateTime? FDlvEta { get; set; }

    public DateTime? FPoddate { get; set; }

    public string FPodpic { get; set; } = null!;

    public string FTruckingco { get; set; } = null!;

    public string FTruckrefno { get; set; } = null!;

    public double FTruckchg { get; set; }

    public string FRemark { get; set; } = null!;

    public string FU1id { get; set; } = null!;

    public DateTime? FU1date { get; set; }

    public string FU2id { get; set; } = null!;

    public DateTime? FU2date { get; set; }

    public Guid Rowguid { get; set; }
}
