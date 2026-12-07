using System;
using System.Collections.Generic;

namespace PlusWebApi.Models;

public partial class TGlSubcodej
{
    public int FId { get; set; }

    public string FCode { get; set; } = null!;

    public string FDesc { get; set; } = null!;

    public Guid Rowguid { get; set; }
}
