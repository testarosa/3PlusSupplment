using System;
using System.Collections.Generic;

namespace PlusWebApi.Models;

public partial class TSecuritytask
{
    public int FId { get; set; }

    public string FDesc { get; set; } = null!;

    public int FGridForm { get; set; }

    public string FDetailForm { get; set; } = null!;

    public string FMenuName { get; set; } = null!;

    public Guid Rowguid { get; set; }
}
