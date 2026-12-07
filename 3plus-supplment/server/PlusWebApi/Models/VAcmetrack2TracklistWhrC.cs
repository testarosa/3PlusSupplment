using System;
using System.Collections.Generic;

namespace PlusWebApi.Models;

public partial class VAcmetrack2TracklistWhrC
{
    public string FxDatabase { get; set; } = null!;

    public string FxTrackType { get; set; } = null!;

    public int FId { get; set; }

    public string FRefNo { get; set; } = null!;

    public string FTruckBlno { get; set; } = null!;

    public int FShipper { get; set; }

    public int FConsignee { get; set; }

    public string FPol { get; set; } = null!;

    public string FPod { get; set; } = null!;

    public string FBookno { get; set; } = null!;

    public string FMarking { get; set; } = null!;

    public string FIpiwrno { get; set; } = null!;

    public string FPono { get; set; } = null!;

    public string FDcarrier { get; set; } = null!;

    public string FDeliveredBy { get; set; } = null!;

    public double FAmount { get; set; }

    public string FCheckNo { get; set; } = null!;

    public string FLocation { get; set; } = null!;

    public string FMaker { get; set; } = null!;

    public string FProno { get; set; } = null!;

    public string FCommodity { get; set; } = null!;

    public string FRemark { get; set; } = null!;

    public string? FShipperName { get; set; }

    public string? FCneeName { get; set; }

    public DateTime? FSignDate { get; set; }

    public DateTime? FReceivedDate { get; set; }

    public string FReceivedBy { get; set; } = null!;

    public string FHazGoods { get; set; } = null!;

    public string FReturnCargo { get; set; } = null!;

    public string FIe { get; set; } = null!;

    public string FLc { get; set; } = null!;

    public DateTime? FU1date { get; set; }

    public int FxFetchid { get; set; }

    public string FUsername { get; set; } = null!;

    public string? FxBranch { get; set; }

    public string? FxBranchPhone { get; set; }

    public string? FxBranchContact { get; set; }

    public string? FAcmeid { get; set; }

    public string FxProgress { get; set; } = null!;
}
