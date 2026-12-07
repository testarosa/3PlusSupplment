using System;
using System.Collections.Generic;

namespace PlusWebApi.Models;

public partial class TAihmain
{
    public int FId { get; set; }

    public int FAimblid { get; set; }

    public string FHawbNo { get; set; } = null!;

    public int FAgent { get; set; }

    public string FAgentRefNo { get; set; } = null!;

    public int FCustomer { get; set; }

    public string FCustRefNo { get; set; } = null!;

    public int FShipper { get; set; }

    public string FSname { get; set; } = null!;

    public int FConsignee { get; set; }

    public string FCname { get; set; } = null!;

    public int FNotify { get; set; }

    public string FNname { get; set; } = null!;

    public int FBroker { get; set; }

    public string FBname { get; set; } = null!;

    public string FBfax { get; set; } = null!;

    public string FBtel { get; set; } = null!;

    public string FBcontact { get; set; } = null!;

    public string FBemail { get; set; } = null!;

    public string FFcode { get; set; } = null!;

    public string FFinalDest { get; set; } = null!;

    public string FForeignDest { get; set; } = null!;

    public int FCfslocation { get; set; }

    public double FPkgs { get; set; }

    public string FPunit { get; set; } = null!;

    public double FGrossWeight { get; set; }

    public double FLgrossWeight { get; set; }

    public double FChgWeight { get; set; }

    public double FLchgWeight { get; set; }

    public string FCommodity { get; set; } = null!;

    public string FPpcc { get; set; } = null!;

    public string FNomi { get; set; } = null!;

    public string FDocPickupBy { get; set; } = null!;

    public DateTime? FDocPickupDate { get; set; }

    public double FProfit { get; set; }

    public string FMark { get; set; } = null!;

    public string FDescription { get; set; } = null!;

    public DateTime? FGodate { get; set; }

    public DateTime? FStorageDate { get; set; }

    public string FFileClosed { get; set; } = null!;

    public string FClosedBy { get; set; } = null!;

    public string FOperator { get; set; } = null!;

    public string FSmanId { get; set; } = null!;

    public string FItclass { get; set; } = null!;

    public DateTime? FPickupDate { get; set; }

    public int FItcarrier { get; set; }

    public string FItno { get; set; } = null!;

    public string FItplace { get; set; } = null!;

    public DateTime? FItdate { get; set; }

    public string FDcodeCustom { get; set; } = null!;

    public string FFcodeCustom { get; set; } = null!;

    public string FOtherDescript { get; set; } = null!;

    public string FImemo { get; set; } = null!;

    public string FPmemo { get; set; } = null!;

    public double FDefaultRate { get; set; }

    public DateTime? FFeta { get; set; }

    public string FU1id { get; set; } = null!;

    public DateTime? FU1date { get; set; }

    public string FU2id { get; set; } = null!;

    public DateTime? FU2date { get; set; }

    public double XPaid { get; set; }

    public string XPchkno { get; set; } = null!;

    public DateTime? XPaiddate { get; set; }

    public int FMultiNameId { get; set; }

    public int FInvoiceto { get; set; }

    public string FAmslinkUserId { get; set; } = null!;

    public int FAmslinkId { get; set; }

    public DateTime? FAmslinkDate { get; set; }

    public string FReleasedBy { get; set; } = null!;

    public DateTime? FWhArrival { get; set; }

    public string FPimsLinkUserId { get; set; } = null!;

    public int FPimsLinkId { get; set; }

    public DateTime? FPimsLinkDate { get; set; }

    public string FIncoTerms { get; set; } = null!;

    public string FAmsblno { get; set; } = null!;

    public string FProjectno { get; set; } = null!;

    public string FSono { get; set; } = null!;

    public int FPimspoid { get; set; }

    public string FShipmentid { get; set; } = null!;

    public DateTime? FNoticedate { get; set; }

    public Guid Rowguid { get; set; }
}
