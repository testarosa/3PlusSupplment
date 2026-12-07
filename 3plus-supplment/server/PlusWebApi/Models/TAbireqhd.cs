using System;
using System.Collections.Generic;

namespace PlusWebApi.Models;

public partial class TAbireqhd
{
    public int FId { get; set; }

    public string FTbname { get; set; } = null!;

    public int FTbid { get; set; }

    public int FAbiid { get; set; }

    public string FCarrier { get; set; } = null!;

    public string FVessel { get; set; } = null!;

    public string FVoyage { get; set; } = null!;

    public DateTime? FArrive { get; set; }

    public string FU1id { get; set; } = null!;

    public DateTime? FU1date { get; set; }

    public string FU2id { get; set; } = null!;

    public DateTime? FU2date { get; set; }

    public Guid Rowguid { get; set; }
}
