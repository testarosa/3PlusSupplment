using System;
using System.Collections.Generic;

namespace PlusWebApi.Models;

public partial class TOihcontainer
{
    public int FId { get; set; }

    public int FOihblid { get; set; }

    public int FOimcntId { get; set; }

    public int FPkgs { get; set; }

    public string FAmslinkUserId { get; set; } = null!;

    public int FAmslinkId { get; set; }

    public DateTime? FAmslinkDate { get; set; }

    public double FCbm { get; set; }

    public double FCft { get; set; }

    public double FKgs { get; set; }

    public double FLbs { get; set; }

    public string FPimsLinkUserId { get; set; } = null!;

    public int FPimsLinkId { get; set; }

    public DateTime? FPimsLinkDate { get; set; }

    public Guid Rowguid { get; set; }
}
