using System;
using System.Collections.Generic;

namespace PlusWebApi.Models;

public partial class TSliphd
{
    public int FId { get; set; }

    public string FType { get; set; } = null!;

    public string FBranch { get; set; } = null!;

    public DateTime? FPostDate { get; set; }

    public int FSeqNo { get; set; }

    public decimal FGdebit { get; set; }

    public decimal FGcredit { get; set; }

    public string FMdesc { get; set; } = null!;

    public string FTbname { get; set; } = null!;

    public int FTbid { get; set; }

    public int FTbtype { get; set; }

    public string FU1id { get; set; } = null!;

    public DateTime? FU1date { get; set; }

    public string FU2id { get; set; } = null!;

    public DateTime? FU2date { get; set; }

    public Guid Rowguid { get; set; }
}
