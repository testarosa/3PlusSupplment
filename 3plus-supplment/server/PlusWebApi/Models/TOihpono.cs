using System;
using System.Collections.Generic;

namespace PlusWebApi.Models;

public partial class TOihpono
{
    public int FId { get; set; }

    public int FOihblid { get; set; }

    public string FPono { get; set; } = null!;

    public string FStyleno { get; set; } = null!;

    public string FItemno { get; set; } = null!;

    public string FRemark { get; set; } = null!;

    public string FSkuno { get; set; } = null!;

    public string FHtscode { get; set; } = null!;

    public string FDescription { get; set; } = null!;

    public int FShipQty { get; set; }

    public double FKgs { get; set; }

    public double FLbs { get; set; }

    public double FCbm { get; set; }

    public double FCft { get; set; }

    public string FShipUnit { get; set; } = null!;

    public string FCoo { get; set; } = null!;

    public double FUprice { get; set; }

    public string FPimsLinkUserId { get; set; } = null!;

    public int FPimsLinkId { get; set; }

    public DateTime? FPimsLinkDate { get; set; }

    public int FPimsPohdlinkId { get; set; }

    public int FPimsPodetlinkId { get; set; }

    public int FCntrlinkId { get; set; }

    public Guid Rowguid { get; set; }
}
