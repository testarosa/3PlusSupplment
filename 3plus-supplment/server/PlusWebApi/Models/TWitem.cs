using System;
using System.Collections.Generic;

namespace PlusWebApi.Models;

public partial class TWitem
{
    public int FId { get; set; }

    public string FCenterNo { get; set; } = null!;

    public string FItemno { get; set; } = null!;

    public string FItemdescription { get; set; } = null!;

    public double FPcsperbox { get; set; }

    public double FWtperbox { get; set; }

    public double FLength { get; set; }

    public double FHeight { get; set; }

    public double FWidth { get; set; }

    public double FCftperbox { get; set; }

    public string FUpccode { get; set; } = null!;

    public string FDlocation { get; set; } = null!;

    public double FInvenBalance { get; set; }

    public string FBoxunit { get; set; } = null!;

    public int FPimsLinkId { get; set; }

    public Guid Rowguid { get; set; }
}
