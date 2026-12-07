using System;
using System.Collections.Generic;

namespace PlusWebApi.Models;

public partial class TCorrdetail
{
    public int FId { get; set; }

    public int FCorrhdid { get; set; }

    public string FItem { get; set; } = null!;

    public string FBefore { get; set; } = null!;

    public string FAfter { get; set; } = null!;

    public Guid Rowguid { get; set; }
}
