using System;
using System.Collections.Generic;

namespace PlusWebApi.Models;

public partial class TInvendetail
{
    public int FId { get; set; }

    public int FInvenhdid { get; set; }

    public double FLength { get; set; }

    public double FWidth { get; set; }

    public double FHeight { get; set; }

    public int FPcs { get; set; }

    public string FUnit { get; set; } = null!;

    public double FDimKgs { get; set; }

    public double FCbm { get; set; }

    public double FAweight { get; set; }

    public string FShipped { get; set; } = null!;

    public string FMode { get; set; } = null!;

    public DateTime? FShippedDate { get; set; }

    public string FBlno { get; set; } = null!;

    public string FTbname { get; set; } = null!;

    public int FTbid { get; set; }

    public int FSeq { get; set; }

    public Guid Rowguid { get; set; }
}
