using System;
using System.Collections.Generic;

namespace PlusWebApi.Models;

public partial class TTrukhd
{
    public int FId { get; set; }

    public int FBookId { get; set; }

    public string FTruckBl { get; set; } = null!;

    public DateTime? FPostDate { get; set; }

    public string FBookno { get; set; } = null!;

    public int FShipper { get; set; }

    public int FCustomer { get; set; }

    public int FNotify { get; set; }

    public int FCarrier { get; set; }

    public string FLoadNo { get; set; } = null!;

    public string FRefNo { get; set; } = null!;

    public string FTrailerNo { get; set; } = null!;

    public string FSealNo { get; set; } = null!;

    public string FScacno { get; set; } = null!;

    public string FProNo { get; set; } = null!;

    public string FChargeType { get; set; } = null!;

    public string FMasterFlag { get; set; } = null!;

    public string FRemark { get; set; } = null!;

    public double FCodAmt { get; set; }

    public int FPcs { get; set; }

    public double FWeight { get; set; }

    public string FU1id { get; set; } = null!;

    public DateTime? FU1date { get; set; }

    public string FU2id { get; set; } = null!;

    public DateTime? FU2date { get; set; }

    public Guid Rowguid { get; set; }
}
