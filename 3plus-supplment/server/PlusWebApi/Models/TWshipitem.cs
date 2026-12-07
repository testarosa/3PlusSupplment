using System;
using System.Collections.Generic;

namespace PlusWebApi.Models;

public partial class TWshipitem
{
    public int FId { get; set; }

    public int FWshiphd { get; set; }

    public string FItemno { get; set; } = null!;

    public double FQty { get; set; }

    public string FLocation { get; set; } = null!;

    public double FBox { get; set; }

    public double FShipqty { get; set; }

    public double FShipbox { get; set; }

    public string FItemremark { get; set; } = null!;

    public int FPimsLinkId { get; set; }

    public Guid Rowguid { get; set; }
}
