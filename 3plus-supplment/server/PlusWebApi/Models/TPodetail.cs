using System;
using System.Collections.Generic;

namespace PlusWebApi.Models;

public partial class TPodetail
{
    public int FId { get; set; }

    public int FPohdid { get; set; }

    public string FPcmodelNo { get; set; } = null!;

    public string FBumodelNo { get; set; } = null!;

    public string FFgcode { get; set; } = null!;

    public int FQty { get; set; }

    public int FPallet { get; set; }

    public double FWeight { get; set; }

    public int FDamage { get; set; }

    public int FQtyin { get; set; }

    public int FQtyout { get; set; }

    public int FPalletout { get; set; }

    public string FRemark { get; set; } = null!;

    public Guid Rowguid { get; set; }
}
