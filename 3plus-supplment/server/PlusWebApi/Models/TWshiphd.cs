using System;
using System.Collections.Generic;

namespace PlusWebApi.Models;

public partial class TWshiphd
{
    public int FId { get; set; }

    public string FCenterNo { get; set; } = null!;

    public string FShiptoNo { get; set; } = null!;

    public string FPono { get; set; } = null!;

    public string FInvono { get; set; } = null!;

    public DateTime? FShipdate { get; set; }

    public string FTrucker { get; set; } = null!;

    public double FBoxcharge { get; set; }

    public double FLabelcharge { get; set; }

    public double FPickcharge { get; set; }

    public double FDoccharge { get; set; }

    public double FPalletcharge { get; set; }

    public double FTotqty { get; set; }

    public double FTotbox { get; set; }

    public string FRemark { get; set; } = null!;

    public string FBranch { get; set; } = null!;

    public string FShipno { get; set; } = null!;

    public string FStatus { get; set; } = null!;

    public DateTime? FOrderdate { get; set; }

    public string FShiptpono { get; set; } = null!;

    public string FFileClosed { get; set; } = null!;

    public string FClosedBy { get; set; } = null!;

    public string FPalletremark { get; set; } = null!;

    public string FU1id { get; set; } = null!;

    public DateTime? FU1date { get; set; }

    public string FU2id { get; set; } = null!;

    public DateTime? FU2date { get; set; }

    public int FPimsLinkId { get; set; }

    public Guid Rowguid { get; set; }
}
