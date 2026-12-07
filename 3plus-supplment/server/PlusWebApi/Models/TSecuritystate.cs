using System;
using System.Collections.Generic;

namespace PlusWebApi.Models;

public partial class TSecuritystate
{
    public int FId { get; set; }

    public int FGroupId { get; set; }

    public int FControlId { get; set; }

    public int FTaskId { get; set; }

    public string FCtrlFlag { get; set; } = null!;

    public Guid Rowguid { get; set; }
}
