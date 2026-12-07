using System;
using System.Collections.Generic;

namespace PlusWebApi.Models;

public partial class TTrukdetail1
{
    public int FId { get; set; }

    public int FTrukhdid { get; set; }

    public int FInvenhdid { get; set; }

    public int FInvendtid { get; set; }

    public int FPcs { get; set; }

    public string FPunit { get; set; } = null!;

    public double FWeight { get; set; }

    public string FHm { get; set; } = null!;

    public string FDescription { get; set; } = null!;

    public string FNmfcno { get; set; } = null!;

    public string FClass { get; set; } = null!;

    public Guid Rowguid { get; set; }
}
