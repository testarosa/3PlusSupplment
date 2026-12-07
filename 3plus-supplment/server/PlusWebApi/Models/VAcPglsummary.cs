using System;
using System.Collections.Generic;

namespace PlusWebApi.Models;

public partial class VAcPglsummary
{
    public string FType { get; set; } = null!;

    public int FTbtype { get; set; }

    public DateTime? FPostDate { get; set; }

    public string FBranch { get; set; } = null!;

    public string FSubCode { get; set; } = null!;

    public string FGlno { get; set; } = null!;

    public string? FGltype { get; set; }

    public string? FGlname { get; set; }

    public decimal FDebit { get; set; }

    public decimal FCredit { get; set; }
}
