using System;
using System.Collections.Generic;

namespace PlusWebApi.Models;

public partial class TWreceiveitem
{
    public int FId { get; set; }

    public int FWreceivehd { get; set; }

    public string FItemno { get; set; } = null!;

    public double FQty { get; set; }

    public string FLocation { get; set; } = null!;

    public double FBox { get; set; }

    public string FItemremark { get; set; } = null!;

    public double FOrdqty { get; set; }

    public string FBoxunit { get; set; } = null!;

    public string FItempono { get; set; } = null!;

    public int FPimsLinkId { get; set; }

    public Guid Rowguid { get; set; }
}
