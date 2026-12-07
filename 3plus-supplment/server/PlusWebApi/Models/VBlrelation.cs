using System;
using System.Collections.Generic;

namespace PlusWebApi.Models;

public partial class VBlrelation
{
    public int FMblid { get; set; }

    public int FTbid { get; set; }

    public string FMtbname { get; set; } = null!;

    public string FTbname { get; set; } = null!;
}
