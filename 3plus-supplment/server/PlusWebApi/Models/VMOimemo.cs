using System;
using System.Collections.Generic;

namespace PlusWebApi.Models;

public partial class VMOimemo
{
    public string FTitle { get; set; } = null!;

    public string FContents { get; set; } = null!;

    public string FTbname { get; set; } = null!;

    public string FBlno { get; set; } = null!;

    public string FType { get; set; } = null!;

    public int FTbid { get; set; }

    public DateTime? FU1date { get; set; }

    public DateTime? FU2date { get; set; }

    public string FU1id { get; set; } = null!;

    public string FU2id { get; set; } = null!;

    public int Mid { get; set; }

    public int FMemoid { get; set; }
}
