using System;
using System.Collections.Generic;

namespace PlusWebApi.Models;

public partial class VInventoryByLoc
{
    public string FCenterNo { get; set; } = null!;

    public string FItemno { get; set; } = null!;

    public string FItemdescription { get; set; } = null!;

    public string FUpccode { get; set; } = null!;

    public string? FLocation { get; set; }

    public double FPcsperbox { get; set; }

    public string FBoxunit { get; set; } = null!;

    public double FWtperbox { get; set; }

    public double FCftperbox { get; set; }

    public double? Onhandqty { get; set; }

    public double? Allqty { get; set; }

    public double? AvailQty { get; set; }

    public double? Onhandpcs { get; set; }

    public double? Allpcs { get; set; }

    public double? Availpcs { get; set; }

    public int FId { get; set; }
}
