using System;
using System.Collections.Generic;

namespace PlusWebApi.Models;

public partial class TAohchg
{
    public int FId { get; set; }

    public int FAohblid { get; set; }

    public int FSeq { get; set; }

    public string FCode { get; set; } = null!;

    public string FDescription { get; set; } = null!;

    public double FPrepaid { get; set; }

    public double FCollect { get; set; }

    public string FU1id { get; set; } = null!;

    public DateTime? FU1date { get; set; }

    public string FU2id { get; set; } = null!;

    public DateTime? FU2date { get; set; }

    public Guid Rowguid { get; set; }
}
