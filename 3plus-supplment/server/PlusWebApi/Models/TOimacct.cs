using System;
using System.Collections.Generic;

namespace PlusWebApi.Models;

public partial class TOimacct
{
    public int FId { get; set; }

    public int FOimblid { get; set; }

    public string FChgCode { get; set; } = null!;

    public string FDescription { get; set; } = null!;

    public double FPrepaid { get; set; }

    public double FCollect { get; set; }

    public string FCarrierAp { get; set; } = null!;

    public string FAmslinkUserId { get; set; } = null!;

    public int FAmslinkId { get; set; }

    public DateTime? FAmslinkDate { get; set; }

    public Guid Rowguid { get; set; }
}
