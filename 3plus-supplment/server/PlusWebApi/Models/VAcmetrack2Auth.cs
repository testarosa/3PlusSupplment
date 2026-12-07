using System;
using System.Collections.Generic;

namespace PlusWebApi.Models;

public partial class VAcmetrack2Auth
{
    public string FxDatabase { get; set; } = null!;

    public int FId { get; set; }

    public string FUsername { get; set; } = null!;

    public string FPassword { get; set; } = null!;

    public string FUsertype { get; set; } = null!;
}
