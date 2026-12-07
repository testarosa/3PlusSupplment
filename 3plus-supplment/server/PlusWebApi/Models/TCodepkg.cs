using System;
using System.Collections.Generic;

namespace PlusWebApi.Models;

public partial class TCodepkg
{
    public int FId { get; set; }

    public string FDesc { get; set; } = null!;

    public string FX12 { get; set; } = null!;

    public string FEdifact { get; set; } = null!;

    public Guid Rowguid { get; set; }
}
