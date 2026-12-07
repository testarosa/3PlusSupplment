using System;
using System.Collections.Generic;

namespace PlusWebApi.Models;

public partial class TSlipdetail
{
    public int FId { get; set; }

    public int FHdid { get; set; }

    public string FStbname { get; set; } = null!;

    public int FStbid { get; set; }

    public int FSeq { get; set; }

    public string FComType { get; set; } = null!;

    public int FComId { get; set; }

    public string FComName { get; set; } = null!;

    public string FGlno { get; set; } = null!;

    public string FSubCode { get; set; } = null!;

    public decimal FDebit { get; set; }

    public decimal FCredit { get; set; }

    public string FCurrency { get; set; } = null!;

    public decimal FExRate { get; set; }

    public decimal FFdebit { get; set; }

    public decimal FFcredit { get; set; }

    public string FMdesc { get; set; } = null!;

    public Guid Rowguid { get; set; }
}
