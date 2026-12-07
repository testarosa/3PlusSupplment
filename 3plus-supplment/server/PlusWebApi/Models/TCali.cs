using System;
using System.Collections.Generic;

namespace PlusWebApi.Models;

public partial class TCali
{
    public int FId { get; set; }

    public string FTbname { get; set; } = null!;

    public int FTbid { get; set; }

    public double FGrossKgs { get; set; }

    public double FGrossLbs { get; set; }

    public double FCbm { get; set; }

    public double FCft { get; set; }

    public int FPkgs { get; set; }

    public string FPunit { get; set; } = null!;

    public string FCommodity { get; set; } = null!;

    public string FCommDesc { get; set; } = null!;

    public string FMark { get; set; } = null!;

    public double FNlength { get; set; }

    public double FClength { get; set; }

    public double FNwidth { get; set; }

    public double FCwidth { get; set; }

    public double FNheight { get; set; }

    public double FCheight { get; set; }

    public string FHblno { get; set; } = null!;

    public int FOhid { get; set; }

    public Guid Rowguid { get; set; }
}
