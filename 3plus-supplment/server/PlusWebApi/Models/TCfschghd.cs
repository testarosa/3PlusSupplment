using System;
using System.Collections.Generic;

namespace PlusWebApi.Models;

public partial class TCfschghd
{
    public int FId { get; set; }

    public int FCfsLocation { get; set; }

    public DateTime? FEffectDate { get; set; }

    public DateTime? FExpireDate { get; set; }

    public string FRateType { get; set; } = null!;

    public Guid Rowguid { get; set; }
}
