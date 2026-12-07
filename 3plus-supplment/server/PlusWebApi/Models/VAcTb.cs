using System;
using System.Collections.Generic;

namespace PlusWebApi.Models;

public partial class VAcTb
{
    public string FGltype { get; set; } = null!;

    public string? FBranch { get; set; }

    public DateTime? FPostDate { get; set; }

    public decimal? FRemainL { get; set; }

    public decimal? FDebitL { get; set; }

    public string? FGlname { get; set; }

    public decimal? FCreditR { get; set; }

    public decimal? FRemainR { get; set; }

    public string? FSort { get; set; }

    public string FGlno { get; set; } = null!;
}
