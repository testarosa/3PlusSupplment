using System;
using System.Collections.Generic;

namespace PlusWebApi.Models;

public partial class TAbireqdet
{
    public int FId { get; set; }

    public string FAbireqhdid { get; set; } = null!;

    public string FMessage { get; set; } = null!;

    public Guid Rowguid { get; set; }
}
