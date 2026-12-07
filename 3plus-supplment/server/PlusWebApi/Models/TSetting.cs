using System;
using System.Collections.Generic;

namespace PlusWebApi.Models;

public partial class TSetting
{
    public int FId { get; set; }

    public string FName { get; set; } = null!;

    public string FValue { get; set; } = null!;

    public string FRelname { get; set; } = null!;

    public int FRelid { get; set; }

    public Guid Rowguid { get; set; }
}
