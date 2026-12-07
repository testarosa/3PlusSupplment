using System;
using System.Collections.Generic;

namespace PlusWebApi.Models;

public partial class TWlocation
{
    public int FId { get; set; }

    public string FLocation { get; set; } = null!;

    public string FStorage { get; set; } = null!;

    public string FZone { get; set; } = null!;

    public string FRow { get; set; } = null!;

    public string FLevel { get; set; } = null!;

    public Guid Rowguid { get; set; }
}
