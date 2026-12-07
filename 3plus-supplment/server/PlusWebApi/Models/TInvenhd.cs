using System;
using System.Collections.Generic;

namespace PlusWebApi.Models;

public partial class TInvenhd
{
    public int FId { get; set; }

    public string FRefNo { get; set; } = null!;

    public DateTime? FReceivedDate { get; set; }

    public string FReceivedBy { get; set; } = null!;

    public string FTruckBlno { get; set; } = null!;

    public string FDcarrier { get; set; } = null!;

    public string FDeliveredBy { get; set; } = null!;

    public string FLocation { get; set; } = null!;

    public double FAmount { get; set; }

    public string FCheckNo { get; set; } = null!;

    public string FMaker { get; set; } = null!;

    public int FShipper { get; set; }

    public string FPono { get; set; } = null!;

    public string FCommodity { get; set; } = null!;

    public string FHazGoods { get; set; } = null!;

    public string FRemark { get; set; } = null!;

    public string FU1id { get; set; } = null!;

    public DateTime? FU1date { get; set; }

    public string FU2id { get; set; } = null!;

    public DateTime? FU2date { get; set; }

    public int FConsignee { get; set; }

    public string FPol { get; set; } = null!;

    public string FPod { get; set; } = null!;

    public string FBookNo { get; set; } = null!;

    public string FMarking { get; set; } = null!;

    public string FIpiwrno { get; set; } = null!;

    public string FProno { get; set; } = null!;

    public string FReturnCargo { get; set; } = null!;

    public string FIe { get; set; } = null!;

    public string FLc { get; set; } = null!;

    public DateTime? FSignDate { get; set; }

    public Guid Rowguid { get; set; }
}
