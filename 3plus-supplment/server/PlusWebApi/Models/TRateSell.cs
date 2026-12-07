using System;
using System.Collections.Generic;

namespace PlusWebApi.Models;

public partial class TRateSell
{
    public int FId { get; set; }

    public int FBuyRateId { get; set; }

    public int FCustomerId { get; set; }

    public double FArate0 { get; set; }

    public double FCrate0 { get; set; }

    public double FArate1 { get; set; }

    public double FCrate1 { get; set; }

    public double FArate2 { get; set; }

    public double FCrate2 { get; set; }

    public double FArate3 { get; set; }

    public double FCrate3 { get; set; }

    public double FArate4 { get; set; }

    public double FCrate4 { get; set; }

    public double FArate5 { get; set; }

    public double FCrate5 { get; set; }

    public double FArate6 { get; set; }

    public double FCrate6 { get; set; }

    public double FArate7 { get; set; }

    public double FCrate7 { get; set; }

    public double FArate8 { get; set; }

    public double FCrate8 { get; set; }

    public string FRemark { get; set; } = null!;

    public string FUser { get; set; } = null!;

    public DateTime? FDate { get; set; }

    public Guid Rowguid { get; set; }
}
