using System;
using System.Collections.Generic;

namespace PlusWebApi.Models;

public partial class VWrmmain
{
    public int FId { get; set; }

    public string FType { get; set; } = null!;

    public string FRefno { get; set; } = null!;

    public string FMblno { get; set; } = null!;

    public string FHblno { get; set; } = null!;

    public int? FCustomer { get; set; }

    public string FCustrefno { get; set; } = null!;

    public int? FEta { get; set; }

    public int? FEtd { get; set; }

    public string FVessel { get; set; } = null!;

    public string FSmanid { get; set; } = null!;

    public int FLcode { get; set; }

    public string FLoadingport { get; set; } = null!;

    public int FDcode { get; set; }

    public string FDischarge { get; set; } = null!;

    public DateTime? FPostdate { get; set; }

    public int FFcode { get; set; }

    public string FFinaldest { get; set; } = null!;

    public int? FFeta { get; set; }

    public string FCommodity { get; set; } = null!;

    public int FPkgs { get; set; }

    public string FPunit { get; set; } = null!;

    public int FKgs { get; set; }

    public int FCbm { get; set; }

    public string FImemo { get; set; } = null!;

    public int FFileclosed { get; set; }

    public string FClosedby { get; set; } = null!;

    public string FBranch { get; set; } = null!;

    public string FU1id { get; set; } = null!;

    public int? FU1date { get; set; }

    public string FU2id { get; set; } = null!;

    public int? FU2date { get; set; }
}
