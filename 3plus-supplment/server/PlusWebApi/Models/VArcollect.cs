using System;
using System.Collections.Generic;

namespace PlusWebApi.Models;

public partial class VArcollect
{
    public string? FSname { get; set; }

    public string? FContact { get; set; }

    public string? FPhone { get; set; }

    public DateTime? FFollowup { get; set; }

    public double? FLastpaidamt { get; set; }

    public string? FCheckno { get; set; }

    public DateTime? FLastpaiddate { get; set; }

    public string? FSmanid { get; set; }

    public int? FTerms { get; set; }

    public int? FAge { get; set; }

    public double? FCurr { get; set; }

    public int? Curdueinvcnt { get; set; }

    public double? FPastdue { get; set; }

    public int? Pastdueinvcnt { get; set; }

    public double? F15 { get; set; }

    public double? F30 { get; set; }

    public double? F45 { get; set; }

    public double? F60 { get; set; }

    public double? F90 { get; set; }

    public double? FOver90 { get; set; }

    public double? FBalance { get; set; }

    public string? FTitle { get; set; }

    public int? FId { get; set; }
}
