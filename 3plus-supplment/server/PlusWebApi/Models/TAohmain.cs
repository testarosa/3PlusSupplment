using System;
using System.Collections.Generic;

namespace PlusWebApi.Models;

public partial class TAohmain
{
    public int FId { get; set; }

    public int FAomblid { get; set; }

    public string FHawbno { get; set; } = null!;

    public DateTime? FBldate { get; set; }

    public string FBltype { get; set; } = null!;

    public int FAgent { get; set; }

    public int FThirdParty { get; set; }

    public int FCustomer { get; set; }

    public string FExpRefNo { get; set; } = null!;

    public int FShipper { get; set; }

    public string FSname { get; set; } = null!;

    public int FConsignee { get; set; }

    public string FCname { get; set; } = null!;

    public int FNotify { get; set; }

    public string FNname { get; set; } = null!;

    public string FPpcc { get; set; } = null!;

    public string FNomi { get; set; } = null!;

    public string FCommodity { get; set; } = null!;

    public int FPkgs { get; set; }

    public string FPunit { get; set; } = null!;

    public double FGrossWeight { get; set; }

    public double FLgrossWeight { get; set; }

    public double FChgWeight { get; set; }

    public double FLchgWeight { get; set; }

    public double FCgrossWeight { get; set; }

    public double FClgrossWeight { get; set; }

    public double FCchgWeight { get; set; }

    public double FClchgWeight { get; set; }

    public string FKl { get; set; } = null!;

    public double FArate { get; set; }

    public string FAcurr { get; set; } = null!;

    public string FAkl { get; set; } = null!;

    public double FAamount { get; set; }

    public double FCrate { get; set; }

    public string FCkl { get; set; } = null!;

    public string FCcurr { get; set; } = null!;

    public double FCamount { get; set; }

    public string FCarVal { get; set; } = null!;

    public string FCusVal { get; set; } = null!;

    public double FIamount { get; set; }

    public double FPwtchg { get; set; }

    public double FPvalchg { get; set; }

    public double FPtax { get; set; }

    public double FPagtchg { get; set; }

    public double FPcarchg { get; set; }

    public double FPtotal { get; set; }

    public double FCwtchg { get; set; }

    public double FCvalchg { get; set; }

    public double FCtax { get; set; }

    public double FCagtchg { get; set; }

    public double FCcarchg { get; set; }

    public double FCtotal { get; set; }

    public double FProfitShare { get; set; }

    public string FMark { get; set; } = null!;

    public string FDescription { get; set; } = null!;

    public string FAccountInfo { get; set; } = null!;

    public string FHandInfo { get; set; } = null!;

    public string FOtherInfo { get; set; } = null!;

    public string FRider { get; set; } = null!;

    public string FShowCharge { get; set; } = null!;

    public string FShowOther { get; set; } = null!;

    public string FShowOtherAmt { get; set; } = null!;

    public string FShowToBy { get; set; } = null!;

    public string FShowPrepaid { get; set; } = null!;

    public string FShowKl { get; set; } = null!;

    public string FIssuedBy { get; set; } = null!;

    public string FFileClosed { get; set; } = null!;

    public string FClosedBy { get; set; } = null!;

    public string FSmanId { get; set; } = null!;

    public double FDefaultRate { get; set; }

    public string FRemark { get; set; } = null!;

    public string FHloadingport { get; set; } = null!;

    public string FHdischarge { get; set; } = null!;

    public int FInvoiceto { get; set; }

    public int FQuoteId { get; set; }

    public string FU1id { get; set; } = null!;

    public DateTime? FU1date { get; set; }

    public string FU2id { get; set; } = null!;

    public DateTime? FU2date { get; set; }

    public int FOohblid { get; set; }

    public string FRecInvoice { get; set; } = null!;

    public string FCorigin { get; set; } = null!;

    public int FUkshipper { get; set; }

    public string FUksname { get; set; } = null!;

    public string FOperator { get; set; } = null!;

    public string FPimsLinkUserId { get; set; } = null!;

    public int FPimsLinkId { get; set; }

    public DateTime? FPimsLinkDate { get; set; }

    public string FIncoTerms { get; set; } = null!;

    public int FPimsImporterId { get; set; }

    public int FPimsShipperId { get; set; }

    public int FPimsConsigneeId { get; set; }

    public string FProjectno { get; set; } = null!;

    public string FSono { get; set; } = null!;

    public int FPimspoid { get; set; }

    public string FShipmentid { get; set; } = null!;

    public DateTime? FNoticedate { get; set; }

    public Guid Rowguid { get; set; }
}
