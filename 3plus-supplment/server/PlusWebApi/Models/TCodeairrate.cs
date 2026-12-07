using System;
using System.Collections.Generic;

namespace PlusWebApi.Models;

public partial class TCodeairrate
{
    public int FId { get; set; }

    public int FCustomer { get; set; }

    public int FAirline { get; set; }

    public string FLcode { get; set; } = null!;

    public string FDcode { get; set; } = null!;

    public double FMin { get; set; }

    public double FUnder45 { get; set; }

    public double FOver45 { get; set; }

    public double FOver100 { get; set; }

    public double FOver300 { get; set; }

    public double FOver500 { get; set; }

    public double FOver1000 { get; set; }

    public Guid Rowguid { get; set; }
}
