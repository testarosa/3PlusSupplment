using System;
using System.Collections.Generic;

namespace PlusWebApi.Models;

public partial class VInventory
{
    public string FCenterNo { get; set; } = null!;

    public string FItemno { get; set; } = null!;

    public string FItemdescription { get; set; } = null!;

    public string FUpccode { get; set; } = null!;

    public string FDlocation { get; set; } = null!;

    public double FPcsperbox { get; set; }

    public string FBoxunit { get; set; } = null!;

    public double FWtperbox { get; set; }

    public double FLength { get; set; }

    public double FHeight { get; set; }

    public double FWidth { get; set; }

    public double FCftperbox { get; set; }

    public double? Onhandqty { get; set; }

    public double Allqty { get; set; }

    public double? AvailQty { get; set; }

    public double? Onhandpcs { get; set; }

    public double Allpcs { get; set; }

    public double? Availpcs { get; set; }

    public int FId { get; set; }

    public int FPimslinkid { get; set; }
}
