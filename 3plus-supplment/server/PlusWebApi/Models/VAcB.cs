using System;
using System.Collections.Generic;

namespace PlusWebApi.Models;

public partial class VAcB
{
    public string FGltype { get; set; } = null!;

    public string FGlgroup { get; set; } = null!;

    public string FGlsubGroup { get; set; } = null!;

    public string FGldescription { get; set; } = null!;

    public string? FBranch { get; set; }

    public string FGlno { get; set; } = null!;

    public string FLevel { get; set; } = null!;

    public DateTime? FPostDate { get; set; }

    public decimal? Amount { get; set; }
}
