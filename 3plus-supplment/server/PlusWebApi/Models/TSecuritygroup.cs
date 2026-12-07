using System;
using System.Collections.Generic;

namespace PlusWebApi.Models;

public partial class TSecuritygroup
{
    public int FIden { get; set; }

    public string FName { get; set; } = null!;

    public string FDesc { get; set; } = null!;

    public string FFlag { get; set; } = null!;

    public Guid Rowguid { get; set; }
}
