using System;
using System.Collections.Generic;

namespace PlusWebApi.Models;

public partial class TWebCenter
{
    public int FId { get; set; }

    public string FCenterNo { get; set; } = null!;

    public string FCenterType { get; set; } = null!;

    public string FName { get; set; } = null!;

    public string FAddress { get; set; } = null!;

    public string FCity { get; set; } = null!;

    public string FState { get; set; } = null!;

    public string FZip { get; set; } = null!;

    public string FPhone { get; set; } = null!;

    public string FFax { get; set; } = null!;

    public double FBoxcharge { get; set; }

    public double FLabelcharge { get; set; }

    public double FPickcharge { get; set; }

    public double FDoccharge { get; set; }

    public string FRemark { get; set; } = null!;

    public string FPassword { get; set; } = null!;

    public string FAttention { get; set; } = null!;

    public int FCustomer { get; set; }

    public int FPimsLinkId { get; set; }

    public Guid Rowguid { get; set; }
}
