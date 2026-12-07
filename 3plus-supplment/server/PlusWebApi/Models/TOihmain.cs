using System;
using System.Collections.Generic;

namespace PlusWebApi.Models;

public partial class TOihmain
{
    public int FId { get; set; }

    public int FOimblid { get; set; }

    public string FHblno { get; set; } = null!;

    public int FCustomer { get; set; }

    public int FShipper { get; set; }

    public string FSname { get; set; } = null!;

    public int FConsignee { get; set; }

    public string FCname { get; set; } = null!;

    public int FNotify { get; set; }

    public string FNname { get; set; } = null!;

    public int FBroker { get; set; }

    public string FBname { get; set; } = null!;

    public string FBtel { get; set; } = null!;

    public string FBfax { get; set; } = null!;

    public string FBemail { get; set; } = null!;

    public string FBcontact { get; set; } = null!;

    public string FCommodity { get; set; } = null!;

    public string FCustRefNo { get; set; } = null!;

    public double FPkgs { get; set; }

    public string FPunit { get; set; } = null!;

    public double FCbm { get; set; }

    public double FDevanCbm { get; set; }

    public double FKgs { get; set; }

    public double FDevanKgs { get; set; }

    public double FLbs { get; set; }

    public double FDevanLbs { get; set; }

    public string FOblcol { get; set; } = null!;

    public DateTime? FObldate { get; set; }

    public string FExpRls { get; set; } = null!;

    public DateTime? FRlsdate { get; set; }

    public string FReleaseBy { get; set; } = null!;

    public int FCfslocation { get; set; }

    public int FFcode { get; set; }

    public string FFinalDest { get; set; } = null!;

    public DateTime? FFeta { get; set; }

    public string FItclass { get; set; } = null!;

    public DateTime? FPickupDate { get; set; }

    public int FItcarrier { get; set; }

    public string FItno { get; set; } = null!;

    public string FItplace { get; set; } = null!;

    public DateTime? FItdate { get; set; }

    public string FDcodeCustom { get; set; } = null!;

    public string FFcodeCustom { get; set; } = null!;

    public string FForeignDest { get; set; } = null!;

    public string FPpcc { get; set; } = null!;

    public string FSmanId { get; set; } = null!;

    public string FMark { get; set; } = null!;

    public string FMarkPkg { get; set; } = null!;

    public string FDescription { get; set; } = null!;

    public string FMarkGross { get; set; } = null!;

    public string FMarkMeasure { get; set; } = null!;

    public DateTime? FGodate { get; set; }

    public DateTime? FLastFreeday { get; set; }

    public string FFileClosed { get; set; } = null!;

    public string FClosedBy { get; set; } = null!;

    public string FOtherDescript { get; set; } = null!;

    public string FOperator { get; set; } = null!;

    public string FSelectContainer { get; set; } = null!;

    public string FMoveType { get; set; } = null!;

    public string FNomi { get; set; } = null!;

    public string FImemo { get; set; } = null!;

    public string FPmemo { get; set; } = null!;

    public double FDefaultRate { get; set; }

    public string FU1id { get; set; } = null!;

    public DateTime? FU1date { get; set; }

    public string FU2id { get; set; } = null!;

    public DateTime? FU2date { get; set; }

    public double XPaid { get; set; }

    public string XPchkno { get; set; } = null!;

    public DateTime? XPaiddate { get; set; }

    public int FMultiNameId { get; set; }

    public string FSubMblSurFix { get; set; } = null!;

    public int FInvoiceto { get; set; }

    public string FDoorMove { get; set; } = null!;

    public DateTime? FAvialDate { get; set; }

    public string FPrevItno { get; set; } = null!;

    public string FPrevItclass { get; set; } = null!;

    public DateTime? FPrevItdate { get; set; }

    public string FPrevItport { get; set; } = null!;

    public string FClearPort { get; set; } = null!;

    public DateTime? FClearDate { get; set; }

    public string FAmsStatus { get; set; } = null!;

    public DateTime? FAmsDate { get; set; }

    public string FHtsno { get; set; } = null!;

    public string FAmslinkUserId { get; set; } = null!;

    public int FAmslinkId { get; set; }

    public DateTime? FAmslinkDate { get; set; }

    public string FCfrmCharge { get; set; } = null!;

    public string FAmsblno { get; set; } = null!;

    public string FTruckLoadno { get; set; } = null!;

    public string FReceiptPlace { get; set; } = null!;

    public string FComplete { get; set; } = null!;

    public string FInvoiceYn { get; set; } = null!;

    public string FCustomStatus { get; set; } = null!;

    public string FRor { get; set; } = null!;

    public string FDoorDlvLocation { get; set; } = null!;

    public DateTime? FDoorDlvEta { get; set; }

    public DateTime? FForeignEta { get; set; }

    public DateTime? FFdarlsDate { get; set; }

    public string FFdahold { get; set; } = null!;

    public string FPodrcvd { get; set; } = null!;

    public string FItdestination { get; set; } = null!;

    public string FIsfno { get; set; } = null!;

    public string FApyn { get; set; } = null!;

    public int FApvendor { get; set; }

    public string FInvoiceTransmit { get; set; } = null!;

    public string FProjectNo { get; set; } = null!;

    public string FSono { get; set; } = null!;

    public string FPimsLinkUserId { get; set; } = null!;

    public int FPimsLinkId { get; set; }

    public DateTime? FPimsLinkDate { get; set; }

    public string FIncoTerms { get; set; } = null!;

    public int FPimspoid { get; set; }

    public string FShipmentid { get; set; } = null!;

    public DateTime? FNoticedate { get; set; }

    public string FEhblno { get; set; } = null!;

    public Guid Rowguid { get; set; }

    public int FIsflinkId { get; set; }
}
