using System;
using System.Collections.Generic;

namespace PlusWebApi.Models;

public partial class TAoinv
{
    public int FId { get; set; }

    public string FTbname { get; set; } = null!;

    public int FTbid { get; set; }

    public int FSeq { get; set; }

    public double FLength { get; set; }

    public double FWidth { get; set; }

    public double FHeight { get; set; }

    public int FPcs { get; set; }

    public double FChgWeight { get; set; }

    public double FLchgWeight { get; set; }

    public Guid Rowguid { get; set; }
}
