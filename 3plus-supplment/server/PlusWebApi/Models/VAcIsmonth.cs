using System;
using System.Collections.Generic;

namespace PlusWebApi.Models;

public partial class VAcIsmonth
{
    public string FGltype { get; set; } = null!;

    public string FGlgroup { get; set; } = null!;

    public string FGldescription { get; set; } = null!;

    public string FGlno { get; set; } = null!;

    public string? FBranch { get; set; }

    public DateTime? FPostDate { get; set; }

    public decimal? Amount { get; set; }

    public string? FSort { get; set; }

    public string FLevel { get; set; } = null!;
}
