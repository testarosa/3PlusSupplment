using System;
using System.Collections.Generic;

namespace PlusWebApi.Models;

public partial class VAcPgldetail
{
    public string? FGlsubgroup { get; set; }

    public string? FGldescription { get; set; }

    public string? FGltype { get; set; }

    public string FType { get; set; } = null!;

    public int FTbtype { get; set; }

    public string FGlno { get; set; } = null!;

    public int FSeqNo { get; set; }

    public string FBranch { get; set; } = null!;

    public string FSubCode { get; set; } = null!;

    public DateTime? FPostDate { get; set; }

    public string FTbname { get; set; } = null!;

    public int FTbid { get; set; }

    public string? FSource { get; set; }

    public string FDescription { get; set; } = null!;

    public string Cominfo { get; set; } = null!;

    public decimal FDebit { get; set; }

    public decimal FCredit { get; set; }
}
