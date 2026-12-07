using System;
using System.Collections.Generic;

namespace PlusWebApi.Models;

public partial class TAommain
{
    public int FId { get; set; }

    public string FMawbNo { get; set; } = null!;

    public string FRefNo { get; set; } = null!;

    public DateTime? FBldate { get; set; }

    public int FAgent { get; set; }

    public DateTime? FEta { get; set; }

    public DateTime? FEtd { get; set; }

    public string FBltype { get; set; } = null!;

    public int FShipper { get; set; }

    public string FFltno { get; set; } = null!;

    public string FLcode { get; set; } = null!;

    public string FLoadingPort { get; set; } = null!;

    public string FDcode { get; set; } = null!;

    public string FDischarge { get; set; } = null!;

    public string FCommodity { get; set; } = null!;

    public string FTo1 { get; set; } = null!;

    public string FBy1 { get; set; } = null!;

    public string FTo2 { get; set; } = null!;

    public string FBy2 { get; set; } = null!;

    public int FCarrier { get; set; }

    public int FIssuingCarrier { get; set; }

    public string FIatacode { get; set; } = null!;

    public string FAccountNo { get; set; } = null!;

    public string FCarrierSpotNo { get; set; } = null!;

    public double FBrate { get; set; }

    public string FBcurr { get; set; } = null!;

    public string FBkl { get; set; } = null!;

    public double FBamount { get; set; }

    public double FIatarate { get; set; }

    public string FIatacurr { get; set; } = null!;

    public string FIatakl { get; set; } = null!;

    public double FIataamount { get; set; }

    public string FCarVal { get; set; } = null!;

    public string FCusVal { get; set; } = null!;

    public double FIamount { get; set; }

    public int FPkgs { get; set; }

    public double FGrossWeight { get; set; }

    public double FLgrossWeight { get; set; }

    public double FChgWeight { get; set; }

    public double FLchgWeight { get; set; }

    public string FKl { get; set; } = null!;

    public string FPpcc { get; set; } = null!;

    public string FMark { get; set; } = null!;

    public string FDescription { get; set; } = null!;

    public string FAccountInfo { get; set; } = null!;

    public string FHandInfo { get; set; } = null!;

    public string FOtherInfo { get; set; } = null!;

    public double FPwtchg { get; set; }

    public double FPvalchg { get; set; }

    public double FPtaxchg { get; set; }

    public double FPagtchg { get; set; }

    public double FPcarchg { get; set; }

    public double FPtotal { get; set; }

    public double FCwtchg { get; set; }

    public double FCvalchg { get; set; }

    public double FCtaxchg { get; set; }

    public double FCagtchg { get; set; }

    public double FCcarChg { get; set; }

    public double FCtotal { get; set; }

    public DateTime? FPostDate { get; set; }

    public string FFileClosed { get; set; } = null!;

    public string FClosedBy { get; set; } = null!;

    public string FBranch { get; set; } = null!;

    public string FRateclass { get; set; } = null!;

    public string FU1id { get; set; } = null!;

    public DateTime? FU1date { get; set; }

    public string FU2id { get; set; } = null!;

    public DateTime? FU2date { get; set; }

    public DateTime? FCutOff { get; set; }

    public string FRemark { get; set; } = null!;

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

    public string FOperator { get; set; } = null!;

    public string FPimsLinkUserId { get; set; } = null!;

    public int FPimsLinkId { get; set; }

    public DateTime? FPimsLinkDate { get; set; }

    public string FPimsAgentName { get; set; } = null!;

    public string FPickupno { get; set; } = null!;

    public Guid Rowguid { get; set; }
}
