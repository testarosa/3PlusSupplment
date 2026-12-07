using System;
using System.Collections.Generic;

namespace PlusWebApi.Models;

public partial class TSecuritycontrol
{
    public int FIden { get; set; }

    public string FDesc { get; set; } = null!;

    public string FName { get; set; } = null!;

    public int FTaskId { get; set; }

    public string FFlag { get; set; } = null!;

    public Guid Rowguid { get; set; }
}
