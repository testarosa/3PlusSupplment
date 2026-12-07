using System;
using System.Collections.Generic;

namespace PlusWebApi.Models;

public partial class VMemoAll
{
    public DateTime? FU1date { get; set; }

    public string FU1id { get; set; } = null!;

    public string? Refno { get; set; }

    public string FTitle { get; set; } = null!;

    public string FContents { get; set; } = null!;

    public string FTbname { get; set; } = null!;

    public int FTbid { get; set; }

    public int FId { get; set; }
}
