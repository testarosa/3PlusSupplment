using System;
using System.Collections.Generic;

namespace PlusWebApi.Models;

public partial class VAcGlaging
{
    public DateTime? FPostDate { get; set; }

    public string FType { get; set; } = null!;

    public string FBranch { get; set; } = null!;

    public string FComType { get; set; } = null!;

    public int FComId { get; set; }

    public string FComName { get; set; } = null!;

    public string FSubCode { get; set; } = null!;

    public string? FGltype { get; set; }

    public string? FGlname { get; set; }

    public string FGlno { get; set; } = null!;

    public decimal FDebit { get; set; }

    public decimal FCredit { get; set; }
}
