using System;
using System.Collections.Generic;

namespace PlusWebApi.Models;

public partial class TDepohd
{
    public int FId { get; set; }

    public int FBillTo { get; set; }

    public int FPaidTo { get; set; }

    public string FReceivedFrom { get; set; } = null!;

    public int FDepositBank { get; set; }

    public DateTime? FDepositDate { get; set; }

    public DateTime? FPostDate { get; set; }

    public string FCheckNo { get; set; } = null!;

    public string FRemark { get; set; } = null!;

    public string FCurrency { get; set; } = null!;

    public string FVoid { get; set; } = null!;

    public DateTime? FVoidDate { get; set; }

    public string FType { get; set; } = null!;

    public string FBlock { get; set; } = null!;

    public string FU1id { get; set; } = null!;

    public DateTime? FU1date { get; set; }

    public string FU2id { get; set; } = null!;

    public DateTime? FU2date { get; set; }

    public string FChkPrint { get; set; } = null!;

    public string FChkPrtId { get; set; } = null!;

    public DateTime? FChkPrtDate { get; set; }

    public Guid Rowguid { get; set; }
}
