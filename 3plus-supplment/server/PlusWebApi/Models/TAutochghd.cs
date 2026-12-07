using System;
using System.Collections.Generic;

namespace PlusWebApi.Models;

public partial class TAutochghd
{
    public int FId { get; set; }

    public int FCustomerId { get; set; }

    public string FIncoterms { get; set; } = null!;

    public DateTime? FEffectDate { get; set; }

    public DateTime? FExpireDate { get; set; }

    public string FDestination { get; set; } = null!;

    public string FImport { get; set; } = null!;

    public string FPayType { get; set; } = null!;

    public string FWgtType { get; set; } = null!;

    public string FShipType { get; set; } = null!;

    public Guid Rowguid { get; set; }
}
