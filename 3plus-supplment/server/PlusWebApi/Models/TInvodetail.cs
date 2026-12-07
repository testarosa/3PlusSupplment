using System;
using System.Collections.Generic;

namespace PlusWebApi.Models;

public partial class TInvodetail
{
    public int FId { get; set; }

    public int FInvohdid { get; set; }

    public string FStbname { get; set; } = null!;

    public int FStbid { get; set; }

    public string FBillingCode { get; set; } = null!;

    public string FDescription { get; set; } = null!;

    public double FRate { get; set; }

    public double FQty { get; set; }

    public double FAmount { get; set; }

    public Guid Rowguid { get; set; }
}
