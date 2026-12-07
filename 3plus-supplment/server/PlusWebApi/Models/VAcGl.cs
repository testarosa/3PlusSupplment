using System;
using System.Collections.Generic;

namespace PlusWebApi.Models;

public partial class VAcGl
{
    public string FGlno { get; set; } = null!;

    public string? FGlfull { get; set; }

    public string FSubCode { get; set; } = null!;

    public string FComName { get; set; } = null!;

    public DateTime? FPostDate { get; set; }

    public int FSeqNo { get; set; }

    public string FType { get; set; } = null!;

    public string FMdesc { get; set; } = null!;

    public decimal FDebit { get; set; }

    public decimal FCredit { get; set; }

    public string FComType { get; set; } = null!;

    public string FBranch { get; set; } = null!;
}
