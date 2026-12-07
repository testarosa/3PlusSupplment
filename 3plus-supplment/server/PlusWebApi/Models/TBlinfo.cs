using System;
using System.Collections.Generic;

namespace PlusWebApi.Models;

public partial class TBlinfo
{
    public int FId { get; set; }

    public string FTbname { get; set; } = null!;

    public int FTbid { get; set; }

    public string FSigshipper { get; set; } = null!;

    public string FSigcarrier { get; set; } = null!;

    public string FFirstcarrier { get; set; } = null!;

    public Guid Rowguid { get; set; }
}
