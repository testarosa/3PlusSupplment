using System;
using System.Collections.Generic;

namespace PlusWebApi.Models;

public partial class VOimTeu
{
    public string? FSvccno { get; set; }

    public string? FLoadingport { get; set; }

    public string? FDischarge { get; set; }

    public string? FFinaldest { get; set; }

    public string? Doordelivery { get; set; }

    public string? FMcommodity { get; set; }

    public string? FSname { get; set; }

    public DateTime? FEtd { get; set; }

    public DateTime? FEta { get; set; }

    public DateTime? FFeta { get; set; }

    public int? Hcnt { get; set; }

    public decimal? FTeu { get; set; }

    public int? F20 { get; set; }

    public int? F40 { get; set; }

    public int? F40h { get; set; }

    public int? F45 { get; set; }
}
