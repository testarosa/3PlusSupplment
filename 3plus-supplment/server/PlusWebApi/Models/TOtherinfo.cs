using System;
using System.Collections.Generic;

namespace PlusWebApi.Models;

public partial class TOtherinfo
{
    public int FId { get; set; }

    public string FTbname { get; set; } = null!;

    public int FTbid { get; set; }

    public string FSeller { get; set; } = null!;

    public string FConsignee { get; set; } = null!;

    public string FBuyer { get; set; } = null!;

    public string FVessel { get; set; } = null!;

    public string FLoadingport { get; set; } = null!;

    public string FDischarge { get; set; } = null!;

    public string FPlofrec { get; set; } = null!;

    public string FInvoicedate { get; set; } = null!;

    public string FTerms { get; set; } = null!;

    public string FDepartdate { get; set; } = null!;

    public string FExpref { get; set; } = null!;

    public string FHblno { get; set; } = null!;

    public DateTime? FIssuedate { get; set; }

    public string FOriginstate { get; set; } = null!;

    public string FMark { get; set; } = null!;

    public string FDescription { get; set; } = null!;

    public string FMarkpkg { get; set; } = null!;

    public string FMarkgross { get; set; } = null!;

    public string FMarkmeasure { get; set; } = null!;

    public string FUnitprice { get; set; } = null!;

    public string FAmount { get; set; } = null!;

    public Guid Rowguid { get; set; }
}
