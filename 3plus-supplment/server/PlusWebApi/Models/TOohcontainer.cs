using System;
using System.Collections.Generic;

namespace PlusWebApi.Models;

public partial class TOohcontainer
{
    public int FId { get; set; }

    public int FOohblid { get; set; }

    public int FOomcntid { get; set; }

    public int FPkgs { get; set; }

    public string FPimsLinkUserId { get; set; } = null!;

    public int FPimsLinkId { get; set; }

    public DateTime? FPimsLinkDate { get; set; }

    public Guid Rowguid { get; set; }
}
