using System;
using System.Collections.Generic;

namespace PlusWebApi.Models;

public partial class TAotherlocal
{
    public int FId { get; set; }

    public string FTbname { get; set; } = null!;

    public int FTbid { get; set; }

    public int FType { get; set; }

    public string FC1 { get; set; } = null!;

    public string FC2 { get; set; } = null!;

    public string FC3 { get; set; } = null!;

    public string FC4 { get; set; } = null!;

    public string FC5 { get; set; } = null!;

    public string FC6 { get; set; } = null!;

    public string FC7 { get; set; } = null!;

    public string FC8 { get; set; } = null!;

    public string FC9 { get; set; } = null!;

    public string FC10 { get; set; } = null!;

    public Guid Rowguid { get; set; }
}
