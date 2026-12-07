using System;
using System.Collections.Generic;

namespace PlusWebApi.Models;

public partial class VBlsumm
{
    public int FMblid { get; set; }

    public int FTbid { get; set; }

    public string FTbname { get; set; } = null!;

    public string? FRefNo { get; set; }

    public DateTime? FPostDate { get; set; }

    public string? FMblno { get; set; }

    public string FBlno { get; set; } = null!;

    public string FEhblno { get; set; } = null!;

    public string? FSmanId { get; set; }

    public string? FAgentRefNo { get; set; }

    public string? FBranch { get; set; }

    public DateTime? FEtd { get; set; }

    public DateTime? FEta { get; set; }

    public int? FCustomer { get; set; }
}
