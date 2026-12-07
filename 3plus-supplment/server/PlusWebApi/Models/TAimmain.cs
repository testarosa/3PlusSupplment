using System;
using System.Collections.Generic;

namespace PlusWebApi.Models;

public partial class TAimmain
{
    public int FId { get; set; }

    public string FRefNo { get; set; } = null!;

    public string FMawbNo { get; set; } = null!;

    public string FSmawbNo { get; set; } = null!;

    public string FManifestNo { get; set; } = null!;

    public int FCarrier { get; set; }

    public int FAgent { get; set; }

    public string FAgentRefNo { get; set; } = null!;

    public string FFltno { get; set; } = null!;

    public int FFlocation { get; set; }

    public DateTime? FEta { get; set; }

    public DateTime? FEtd { get; set; }

    public string FLcode { get; set; } = null!;

    public string FLoadingPort { get; set; } = null!;

    public string FDcode { get; set; } = null!;

    public string FDischarge { get; set; } = null!;

    public string FPpcc { get; set; } = null!;

    public int FPkgs { get; set; }

    public double FGrossWeight { get; set; }

    public double FLgrossWeight { get; set; }

    public double FChgWeight { get; set; }

    public double FLchgWeight { get; set; }

    public string FCurrency { get; set; } = null!;

    public DateTime? FStorageDate { get; set; }

    public DateTime? FGodate { get; set; }

    public DateTime? FPostDate { get; set; }

    public string FFileClosed { get; set; } = null!;

    public string FClosedBy { get; set; } = null!;

    public string FVesselFlag { get; set; } = null!;

    public string FCountry { get; set; } = null!;

    public string FBranch { get; set; } = null!;

    public string FU1id { get; set; } = null!;

    public DateTime? FU1date { get; set; }

    public string FU2id { get; set; } = null!;

    public DateTime? FU2date { get; set; }

    public string FAmslinkUserId { get; set; } = null!;

    public int FAmslinkId { get; set; }

    public DateTime? FAmslinkDate { get; set; }

    public string FOperator { get; set; } = null!;

    public DateTime? FPickupdate { get; set; }

    public string FPickuploc { get; set; } = null!;

    public DateTime? FAtd { get; set; }

    public string FAtdloc { get; set; } = null!;

    public DateTime? FCustomrls { get; set; }

    public string FCustmrlsloc { get; set; } = null!;

    public DateTime? FAta { get; set; }

    public string FAtaloc { get; set; } = null!;

    public DateTime? FAvail { get; set; }

    public string FAvailloc { get; set; } = null!;

    public DateTime? FDelivery { get; set; }

    public string FDelvloc { get; set; } = null!;

    public string FPimsLinkUserId { get; set; } = null!;

    public int FPimsLinkId { get; set; }

    public DateTime? FPimsLinkDate { get; set; }

    public string FPimsAgentName { get; set; } = null!;

    public string FPickupno { get; set; } = null!;

    public Guid Rowguid { get; set; }
}
