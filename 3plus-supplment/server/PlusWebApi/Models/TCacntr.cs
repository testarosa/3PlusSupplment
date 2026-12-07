using System;
using System.Collections.Generic;

namespace PlusWebApi.Models;

public partial class TCacntr
{
    public int FId { get; set; }

    public string FTbname { get; set; } = null!;

    public int FTbid { get; set; }

    public string FReqType { get; set; } = null!;

    public string FFstype { get; set; } = null!;

    public string FIsotype { get; set; } = null!;

    public int FQty { get; set; }

    public string FTrafficMode { get; set; } = null!;

    public string FCntrNo { get; set; } = null!;

    public string FSealNo { get; set; } = null!;

    public double FGrossKgs { get; set; }

    public double FGrossLbs { get; set; }

    public double FCbm { get; set; }

    public double FCft { get; set; }

    public string FReefer { get; set; } = null!;

    public double FMinCel { get; set; }

    public double FMinFah { get; set; }

    public double FMaxCel { get; set; }

    public double FMaxFah { get; set; }

    public int FHumidity { get; set; }

    public double FAirflow { get; set; }

    public string FVent { get; set; } = null!;

    public DateTime? FPickup { get; set; }

    public Guid Rowguid { get; set; }
}
