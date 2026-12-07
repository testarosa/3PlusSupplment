using System;
using System.Collections.Generic;

namespace PlusWebApi.Models;

public partial class TOimmain
{
    public int FId { get; set; }

    public string FMblno { get; set; } = null!;

    public string FRefNo { get; set; } = null!;

    public string FAgentRefNo { get; set; } = null!;

    public string FSmblno { get; set; } = null!;

    public string FMCommodity { get; set; } = null!;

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

    public int FCylocation { get; set; }

    public int FCfslocation { get; set; }

    public DateTime? FPostDate { get; set; }

    public string FLclfcl { get; set; } = null!;

    public int FItcarrier { get; set; }

    public string FItno { get; set; } = null!;

    public string FItplace { get; set; } = null!;

    public string FItclass { get; set; } = null!;

    public DateTime? FItdate { get; set; }

    public int FFcode { get; set; }

    public string FFinalDest { get; set; } = null!;

    public DateTime? FFeta { get; set; }

    public string FVesselFlag { get; set; } = null!;

    public string FCountry { get; set; } = null!;

    public string FPpcc { get; set; } = null!;

    public string FSvccno { get; set; } = null!;

    public int FEmptyRtn { get; set; }

    public string FFeederVessel { get; set; } = null!;

    public string FMoveType { get; set; } = null!;

    public string FExpRls { get; set; } = null!;

    public DateTime? FRlsdate { get; set; }

    public string FShowAgent { get; set; } = null!;

    public double FProfitShare { get; set; }

    public string FFileClosed { get; set; } = null!;

    public string FClosedBy { get; set; } = null!;

    public string FDevanRemark { get; set; } = null!;

    public string FBranch { get; set; } = null!;

    public string FU1id { get; set; } = null!;

    public DateTime? FU1date { get; set; }

    public string FU2id { get; set; } = null!;

    public DateTime? FU2date { get; set; }

    public string FAmslinkUserId { get; set; } = null!;

    public int FAmslinkId { get; set; }

    public DateTime? FAmslinkDate { get; set; }

    public string FOperator { get; set; } = null!;

    public string FLotNo { get; set; } = null!;

    public string FPierPass { get; set; } = null!;

    public string FCtf { get; set; } = null!;

    public string FOfrtCfrm { get; set; } = null!;

    public string FOfrtHold { get; set; } = null!;

    public DateTime? FObldate { get; set; }

    public DateTime? FPnldate { get; set; }

    public string FPimsLinkUserId { get; set; } = null!;

    public int FPimsLinkId { get; set; }

    public DateTime? FPimsLinkDate { get; set; }

    public Guid Rowguid { get; set; }

    public string FEbl { get; set; } = null!;

    public int FIsflinkId { get; set; }
}
