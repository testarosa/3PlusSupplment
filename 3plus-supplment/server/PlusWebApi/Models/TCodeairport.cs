using System;
using System.Collections.Generic;

namespace PlusWebApi.Models;

public partial class TCodeairport
{
    public string FCode { get; set; } = null!;

    public string FPortName { get; set; } = null!;

    public string FUscode { get; set; } = null!;

    public Guid Rowguid { get; set; }
}
