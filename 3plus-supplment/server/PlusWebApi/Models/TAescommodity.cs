using System;
using System.Collections.Generic;

namespace PlusWebApi.Models;

public partial class TAescommodity
{
    public int FId { get; set; }

    public int FAesmainid { get; set; }

    public string FQualifier { get; set; } = null!;

    public string FCode { get; set; } = null!;

    public string FUnit1 { get; set; } = null!;

    public int FQty1 { get; set; }

    public string FUnit2 { get; set; } = null!;

    public int FQty2 { get; set; }

    public double FPrice { get; set; }

    public double FKgs { get; set; }

    public string FFd { get; set; } = null!;

    public string FMarks { get; set; } = null!;

    public Guid Rowguid { get; set; }
}
