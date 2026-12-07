using System;
using System.Collections.Generic;

namespace PlusWebApi.Models;

public partial class TEdiacdetail
{
    public int FId { get; set; }

    public int FEdihdid { get; set; }

    public int FSeqno { get; set; }

    public string FCode { get; set; } = null!;

    public string FDescription { get; set; } = null!;

    public string FAcctNo { get; set; } = null!;

    public double FAmount { get; set; }

    public Guid Rowguid { get; set; }
}
