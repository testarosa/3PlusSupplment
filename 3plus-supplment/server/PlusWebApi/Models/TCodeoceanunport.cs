using System;
using System.Collections.Generic;

namespace PlusWebApi.Models;

public partial class TCodeoceanunport
{
    public int FId { get; set; }

    public string FUncode { get; set; } = null!;

    public string FUnportName { get; set; } = null!;

    public string FUncountry { get; set; } = null!;

    public string FUscode { get; set; } = null!;

    public Guid Rowguid { get; set; }
}
