using System;
using System.Collections.Generic;

namespace PlusWebApi.Models;

public partial class TJourhd
{
    public int FId { get; set; }

    public DateTime? FPostDate { get; set; }

    public string FDescript { get; set; } = null!;

    public double FGdebit { get; set; }

    public double FGcredit { get; set; }

    public string FCurrency { get; set; } = null!;

    public string FBranch { get; set; } = null!;

    public int FType { get; set; }

    public string FU1id { get; set; } = null!;

    public DateTime? FU1date { get; set; }

    public string FU2id { get; set; } = null!;

    public DateTime? FU2date { get; set; }

    public Guid Rowguid { get; set; }
}
