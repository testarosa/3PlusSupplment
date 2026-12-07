using System;
using System.Collections.Generic;

namespace PlusWebApi.Models;

public partial class TOimcontainer
{
    public int FId { get; set; }

    public int FOimblid { get; set; }

    public string FContainerNo { get; set; } = null!;

    public string FConType { get; set; } = null!;

    public string FSealNo { get; set; } = null!;

    public DateTime? FGodate { get; set; }

    public DateTime? FLastFreeDay { get; set; }

    public string FPickupNo { get; set; } = null!;

    public string FAmslinkUserId { get; set; } = null!;

    public int FAmslinkId { get; set; }

    public DateTime? FAmslinkDate { get; set; }

    public string FPickuplOc { get; set; } = null!;

    public DateTime? FIndate { get; set; }

    public DateTime? FOutDate { get; set; }

    public DateTime? FEmptyReturn { get; set; }

    public int FPkgs { get; set; }

    public double FKgs { get; set; }

    public double FLbs { get; set; }

    public DateTime? FOrd { get; set; }

    public DateTime? FLoadDate { get; set; }

    public DateTime? FAtd { get; set; }

    public DateTime? FAta { get; set; }

    public DateTime? FUnloadDate { get; set; }

    public DateTime? FCfsdate { get; set; }

    public DateTime? FRatd { get; set; }

    public DateTime? FRata { get; set; }

    public DateTime? FPudate { get; set; }

    public DateTime? FDcdate { get; set; }

    public string FIndateLoc { get; set; } = null!;

    public string FOutDateLoc { get; set; } = null!;

    public string FEmptyReturnLoc { get; set; } = null!;

    public string FOrdLoc { get; set; } = null!;

    public string FLoadDateLoc { get; set; } = null!;

    public string FAtdLoc { get; set; } = null!;

    public string FAtaLoc { get; set; } = null!;

    public string FUnloadDatELoc { get; set; } = null!;

    public string FCfsdateLoc { get; set; } = null!;

    public string FRatdLoc { get; set; } = null!;

    public string FRataLoc { get; set; } = null!;

    public string FPudateLoc { get; set; } = null!;

    public string FDcdateLoc { get; set; } = null!;

    public DateTime? FCarrierRls { get; set; }

    public DateTime? FBookingDate { get; set; }

    public DateTime? FCustomRls { get; set; }

    public string FCarrierRlsLoc { get; set; } = null!;

    public string FBookingLoc { get; set; } = null!;

    public string FCustomRlsLoc { get; set; } = null!;

    public string FPimsLinkUserId { get; set; } = null!;

    public int FPimsLinkId { get; set; }

    public DateTime? FPimsLinkDate { get; set; }

    public Guid Rowguid { get; set; }

    public int FIsflinkId { get; set; }
}
