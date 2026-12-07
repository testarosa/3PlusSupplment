using System;
using System.Collections.Generic;

namespace PlusWebApi.Models;

public partial class TAesveh
{
    public int FId { get; set; }

    public int FAesmainid { get; set; }

    public string FVehid { get; set; } = null!;

    public string FVehidqual { get; set; } = null!;

    public string FTitleno { get; set; } = null!;

    public string FTitlestate { get; set; } = null!;

    public Guid Rowguid { get; set; }
}
