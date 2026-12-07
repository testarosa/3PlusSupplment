using System;
using System.Collections.Generic;

namespace PlusWebApi.Models;

public partial class TTloadhd
{
    public int FId { get; set; }

    public string FLoadNo { get; set; } = null!;

    public int FTruckingCo { get; set; }

    public int FWarehouse { get; set; }

    public DateTime? FTruckingEtd { get; set; }

    public double FAmount { get; set; }

    public DateTime? FPostDate { get; set; }

    public string FRemark { get; set; } = null!;

    public string FU1id { get; set; } = null!;

    public DateTime? FU1date { get; set; }

    public string FU2id { get; set; } = null!;

    public DateTime? FU2date { get; set; }

    public Guid Rowguid { get; set; }
}
