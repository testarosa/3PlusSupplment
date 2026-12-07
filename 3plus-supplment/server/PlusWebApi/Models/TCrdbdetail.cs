using System;
using System.Collections.Generic;

namespace PlusWebApi.Models;

public partial class TCrdbdetail
{
    public int FId { get; set; }

    public int FCrDbHdid { get; set; }

    public string FStbname { get; set; } = null!;

    public int FStbid { get; set; }

    public string FCrdbcode { get; set; } = null!;

    public string FDescription { get; set; } = null!;

    public double FRevenue { get; set; }

    public double FCost { get; set; }

    public string FPpcc { get; set; } = null!;

    public double FDebit { get; set; }

    public double FCredit { get; set; }

    public string FPshare { get; set; } = null!;

    public string FPshareField { get; set; } = null!;

    public Guid Rowguid { get; set; }
}
