using System;
using System.Collections.Generic;

namespace PlusWebApi.Models;

public partial class TOohmain
{
    public int FId { get; set; }

    public int FOomblid { get; set; }

    public string FHblno { get; set; } = null!;

    public int FCustomer { get; set; }

    public int FShipper { get; set; }

    public string FSname { get; set; } = null!;

    public int FConsignee { get; set; }

    public string FCname { get; set; } = null!;

    public int FNotify { get; set; }

    public string FNname { get; set; } = null!;

    public int FAgent { get; set; }

    public string FCommodity { get; set; } = null!;

    public string FExPref { get; set; } = null!;

    public int FCarrier { get; set; }

    public string FVessel { get; set; } = null!;

    public string FVoyage { get; set; } = null!;

    public string FPlofrec { get; set; } = null!;

    public string FPlofdel { get; set; } = null!;

    public int FLcode { get; set; }

    public string FLoadingPort { get; set; } = null!;

    public int FDcode { get; set; }

    public string FDisCharge { get; set; } = null!;

    public string FFinalDest { get; set; } = null!;

    public double FPkgs { get; set; }

    public string FPunit { get; set; } = null!;

    public double FCbm { get; set; }

    public double FKgs { get; set; }

    public double FLbs { get; set; }

    public DateTime? FIssueDate { get; set; }

    public DateTime? FOnboardDate { get; set; }

    public string FOscode { get; set; } = null!;

    public string FDccode { get; set; } = null!;

    public string FOriginState { get; set; } = null!;

    public string FDestCountry { get; set; } = null!;

    public string FOnwardRoute { get; set; } = null!;

    public int FForwardAgent { get; set; }

    public string FTranShipment { get; set; } = null!;

    public string FIssuedBy { get; set; } = null!;

    public string FMoveType { get; set; } = null!;

    public string FLclfcl { get; set; } = null!;

    public int FLoaded { get; set; }

    public int FCheckIn { get; set; }

    public string FNobl { get; set; } = null!;

    public double FProfitShare { get; set; }

    public string FIssuePlace { get; set; } = null!;

    public string FPpcc { get; set; } = null!;

    public string FSmanId { get; set; } = null!;

    public string FOperator { get; set; } = null!;

    public string FNomi { get; set; } = null!;

    public string FMark { get; set; } = null!;

    public string FDescription { get; set; } = null!;

    public string FMarkPkg { get; set; } = null!;

    public string FMarkGross { get; set; } = null!;

    public string FMarkMeasure { get; set; } = null!;

    public string FMarkOnboard { get; set; } = null!;

    public double FArate { get; set; }

    public string FAcurr { get; set; } = null!;

    public double FAamount { get; set; }

    public double FCrate { get; set; }

    public string FCcurr { get; set; } = null!;

    public double FCamount { get; set; }

    public string FRider { get; set; } = null!;

    public string FShowCharge { get; set; } = null!;

    public string FFileClosed { get; set; } = null!;

    public string FClosedBy { get; set; } = null!;

    public string FHbookingNo { get; set; } = null!;

    public string FBookedBy { get; set; } = null!;

    public string FBookRemark { get; set; } = null!;

    public DateTime? FBookEtd { get; set; }

    public DateTime? FBookEta { get; set; }

    public DateTime? FRailCutOff { get; set; }

    public DateTime? FPortCutOff { get; set; }

    public DateTime? FWhseCutOff { get; set; }

    public int FRcveWhse { get; set; }

    public string FCbookingNo { get; set; } = null!;

    public string FCbookedBy { get; set; } = null!;

    public DateTime? FBookDate { get; set; }

    public int FQuoteId { get; set; }

    public double FDefaultRate { get; set; }

    public string FCarrierName { get; set; } = null!;

    public string FSubAgentBl { get; set; } = null!;

    public string FU1id { get; set; } = null!;

    public DateTime? FU1date { get; set; }

    public string FU2id { get; set; } = null!;

    public DateTime? FU2date { get; set; }

    public int FMultiNameId { get; set; }

    public string FDocReceiptNo { get; set; } = null!;

    public string FXtnno { get; set; } = null!;

    public int FInvoiceto { get; set; }

    public string FEquipment { get; set; } = null!;

    public string FProjectNo { get; set; } = null!;

    public string FSono { get; set; } = null!;

    public string FExpBl { get; set; } = null!;

    public string FPimsLinkUserId { get; set; } = null!;

    public int FPimsLinkId { get; set; }

    public DateTime? FPimsLinkDate { get; set; }

    public int FPimspoid { get; set; }

    public string FShipmentid { get; set; } = null!;

    public DateTime? FNoticedate { get; set; }

    public string FEhblno { get; set; } = null!;

    public Guid Rowguid { get; set; }
}
