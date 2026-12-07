using System;
using System.Collections.Generic;

namespace PlusWebApi.Models;

public partial class TOomacct
{
    public int FId { get; set; }

    public int FOomblid { get; set; }

    public string FChgCode { get; set; } = null!;

    public string FDescription { get; set; } = null!;

    public double FPrepaid { get; set; }

    public double FCollect { get; set; }

    public string FCarrierAp { get; set; } = null!;

    public Guid Rowguid { get; set; }
}
