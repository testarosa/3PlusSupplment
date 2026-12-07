using System;
using System.Collections.Generic;

namespace PlusWebApi.Models;

public partial class TCodeoceanport
{
    public int FId { get; set; }

    public string FCode { get; set; } = null!;

    public string FPortName { get; set; } = null!;

    public int FCfs { get; set; }

    public int FCy { get; set; }

    public Guid Rowguid { get; set; }
}
