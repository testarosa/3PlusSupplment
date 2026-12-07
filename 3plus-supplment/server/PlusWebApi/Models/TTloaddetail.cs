using System;
using System.Collections.Generic;

namespace PlusWebApi.Models;

public partial class TTloaddetail
{
    public int FId { get; set; }

    public int FTloadHdid { get; set; }

    public int FStop { get; set; }

    public int FOihblid { get; set; }

    public double FPkgs { get; set; }

    public double FCbm { get; set; }

    public double FLbs { get; set; }

    public DateTime? FEta { get; set; }

    public Guid Rowguid { get; set; }
}
