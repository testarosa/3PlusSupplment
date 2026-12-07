using System;
using System.Collections.Generic;

namespace PlusWebApi.Models;

public partial class TCodescac
{
    public int FId { get; set; }

    public string FCode { get; set; } = null!;

    public string FCarrierName { get; set; } = null!;

    public int FCompanyId { get; set; }

    public Guid Rowguid { get; set; }
}
