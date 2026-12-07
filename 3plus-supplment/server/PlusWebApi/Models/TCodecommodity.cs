using System;
using System.Collections.Generic;

namespace PlusWebApi.Models;

public partial class TCodecommodity
{
    public int FId { get; set; }

    public string FDescription { get; set; } = null!;

    public Guid Rowguid { get; set; }
}
