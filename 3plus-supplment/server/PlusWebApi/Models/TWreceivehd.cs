using System;
using System.Collections.Generic;

namespace PlusWebApi.Models;

public partial class TWreceivehd
{
    public int FId { get; set; }

    public string FCenterNo { get; set; } = null!;

    public string FPono { get; set; } = null!;

    public string FReceiveno { get; set; } = null!;

    public DateTime? FReceivedate { get; set; }

    public string FVendor { get; set; } = null!;

    public string FTrucker { get; set; } = null!;

    public string FRemark { get; set; } = null!;

    public string FBranch { get; set; } = null!;

    public string FPalletremark { get; set; } = null!;

    public string FFileClosed { get; set; } = null!;

    public string FClosedBy { get; set; } = null!;

    public string FU1id { get; set; } = null!;

    public DateTime? FU1date { get; set; }

    public string FU2id { get; set; } = null!;

    public DateTime? FU2date { get; set; }

    public DateTime? FOrderDate { get; set; }

    public DateTime? FExpdate { get; set; }

    public int FStatus { get; set; }

    public int FPimsLinkId { get; set; }

    public Guid Rowguid { get; set; }
}
