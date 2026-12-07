using System;
using System.Collections.Generic;

namespace PlusWebApi.Models;

public partial class TAesvid
{
    public int FId { get; set; }

    public int FAesmainid { get; set; }

    public string FInitial { get; set; } = null!;

    public string FEqno { get; set; } = null!;

    public string FSealno { get; set; } = null!;

    public Guid Rowguid { get; set; }
}
