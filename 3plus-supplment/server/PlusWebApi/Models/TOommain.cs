using System;
using System.Collections.Generic;

namespace PlusWebApi.Models;

public partial class TOommain
{
    public int FId { get; set; }

    public string FMblno { get; set; } = null!;

    public string FSmblno { get; set; } = null!;

    public string FRefNo { get; set; } = null!;

    public string FBookingNo { get; set; } = null!;

    public int FAgent { get; set; }

    public DateTime? FEta { get; set; }

    public DateTime? FEtd { get; set; }

    public string FVessel { get; set; } = null!;

    public string FVoyage { get; set; } = null!;

    public int FSteamShip { get; set; }

    public int FCarrier { get; set; }

    public int FLcode { get; set; }

    public string FLoadingPort { get; set; } = null!;

    public int FDcode { get; set; }

    public string FDisCharge { get; set; } = null!;

    public DateTime? FPostDate { get; set; }

    public int FRstation { get; set; }

    public string FLclfcl { get; set; } = null!;

    public string FPlofrec { get; set; } = null!;

    public string FPlofdel { get; set; } = null!;

    public double FBrokerAge { get; set; }

    public string FPpcc { get; set; } = null!;

    public string FSvccno { get; set; } = null!;

    public string FMoveType { get; set; } = null!;

    public string FBltype { get; set; } = null!;

    public string FShowAgent { get; set; } = null!;

    public double FProfitShare { get; set; }

    public string FFileClosed { get; set; } = null!;

    public string FClosedBy { get; set; } = null!;

    public DateTime? FCutOffDate { get; set; }

    public string FCoLoad { get; set; } = null!;

    public string FDirectBl { get; set; } = null!;

    public int FShipper { get; set; }

    public string FSname { get; set; } = null!;

    public int FConsignee { get; set; }

    public string FCname { get; set; } = null!;

    public int FNotify { get; set; }

    public string FNname { get; set; } = null!;

    public int FForwardAgent { get; set; }

    public string FFname { get; set; } = null!;

    public string FMark { get; set; } = null!;

    public string FDescription { get; set; } = null!;

    public string FMarkPkg { get; set; } = null!;

    public string FMarkGross { get; set; } = null!;

    public string FMarkMeasure { get; set; } = null!;

    public string FMarkOnboard { get; set; } = null!;

    public string FBranch { get; set; } = null!;

    public string FU1id { get; set; } = null!;

    public DateTime? FU1date { get; set; }

    public string FU2id { get; set; } = null!;

    public DateTime? FU2date { get; set; }

    public string FLotNo { get; set; } = null!;

    public string FOperator { get; set; } = null!;

    public string FPimsLinkUserId { get; set; } = null!;

    public int FPimsLinkId { get; set; }

    public DateTime? FPimsLinkDate { get; set; }

    public string FMxtnno { get; set; } = null!;

    public Guid Rowguid { get; set; }
}
