using System;
using System.Collections.Generic;

namespace PlusWebApi.Models;

public partial class TDepodetail
{
    public int FId { get; set; }

    public int FDepohdid { get; set; }

    public string FTbname { get; set; } = null!;

    public int FTbid { get; set; }

    public double FAmount { get; set; }

    public string FGlno { get; set; } = null!;

    public string FDescription { get; set; } = null!;

    public int FSeq { get; set; }

    public string FBranch { get; set; } = null!;

    public string FOthInvNo { get; set; } = null!;

    public Guid Rowguid { get; set; }
}
