using System;
using System.Collections.Generic;

namespace PlusWebApi.Models;

public partial class VAcmetrack2ContainersOeU
{
    public string FxItem { get; set; } = null!;

    public string? FxValues { get; set; }

    public string FxDatabase { get; set; } = null!;

    public int FxOohblid { get; set; }

    public int FOomblid { get; set; }

    public string FHblno { get; set; } = null!;

    public int FCustomer { get; set; }

    public string FFinaldest { get; set; } = null!;

    public string FMblno { get; set; } = null!;

    public string FLoadingport { get; set; } = null!;

    public string FDischarge { get; set; } = null!;

    public DateTime? FEtd { get; set; }

    public DateTime? FEta { get; set; }

    public int FLcode { get; set; }

    public int FDcode { get; set; }

    public string FContainerno { get; set; } = null!;

    public int FIuserhdid { get; set; }

    public string FUsername { get; set; } = null!;

    public string? FxLcode { get; set; }

    public string? FxDcode { get; set; }
}
