using System;
using System.Collections.Generic;

namespace PlusWebApi.Models;

public partial class TGenmain
{
    public int FId { get; set; }

    public string FType { get; set; } = null!;

    public string FRefNo { get; set; } = null!;

    public string FMblno { get; set; } = null!;

    public string FHblno { get; set; } = null!;

    public int FCustomer { get; set; }

    public string FCustRefNo { get; set; } = null!;

    public DateTime? FEta { get; set; }

    public DateTime? FEtd { get; set; }

    public string FVessel { get; set; } = null!;

    public string FSmanId { get; set; } = null!;

    public int FLcode { get; set; }

    public string FLoadingPort { get; set; } = null!;

    public int FDcode { get; set; }

    public string FDisCharge { get; set; } = null!;

    public DateTime? FPostDate { get; set; }

    public int FFcode { get; set; }

    public string FFinalDest { get; set; } = null!;

    public DateTime? FFeta { get; set; }

    public string FCommodity { get; set; } = null!;

    public double FPkgs { get; set; }

    public string FPunit { get; set; } = null!;

    public double FKgs { get; set; }

    public double FLbs { get; set; }

    public double FCbm { get; set; }

    public string FImemo { get; set; } = null!;

    public string FPmemo { get; set; } = null!;

    public string FFileClosed { get; set; } = null!;

    public string FClosedBy { get; set; } = null!;

    public string FBranch { get; set; } = null!;

    public string FU1id { get; set; } = null!;

    public DateTime? FU1date { get; set; }

    public string FU2id { get; set; } = null!;

    public DateTime? FU2date { get; set; }

    public Guid Rowguid { get; set; }
}
