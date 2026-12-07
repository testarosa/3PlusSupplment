using System;
using System.Collections.Generic;

namespace PlusWebApi.Models;

public partial class TOdtcUom
{
    public string FCode { get; set; } = null!;

    public string FDescription { get; set; } = null!;

    public Guid Rowguid { get; set; }
}
