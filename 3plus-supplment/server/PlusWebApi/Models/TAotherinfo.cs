using System;
using System.Collections.Generic;

namespace PlusWebApi.Models;

public partial class TAotherinfo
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

    public int FN1 { get; set; }

    public int FN2 { get; set; }

    public int FN3 { get; set; }

    public int FN4 { get; set; }

    public int FN5 { get; set; }

    public int FN6 { get; set; }

    public int FN7 { get; set; }

    public int FN8 { get; set; }

    public int FN9 { get; set; }

    public int FN10 { get; set; }

    public DateTime? FD1 { get; set; }

    public DateTime? FD2 { get; set; }

    public DateTime? FD3 { get; set; }

    public DateTime? FD4 { get; set; }

    public DateTime? FD5 { get; set; }

    public DateTime? FD6 { get; set; }

    public DateTime? FD7 { get; set; }

    public DateTime? FD8 { get; set; }

    public DateTime? FD9 { get; set; }

    public DateTime? FD10 { get; set; }

    public double FF1 { get; set; }

    public double FF2 { get; set; }

    public double FF3 { get; set; }

    public double FF4 { get; set; }

    public double FF5 { get; set; }

    public double FF6 { get; set; }

    public double FF7 { get; set; }

    public double FF8 { get; set; }

    public double FF9 { get; set; }

    public double FF10 { get; set; }

    public string FU1id { get; set; } = null!;

    public DateTime? FU1date { get; set; }

    public string FU2id { get; set; } = null!;

    public DateTime? FU2date { get; set; }

    public Guid Rowguid { get; set; }
}
