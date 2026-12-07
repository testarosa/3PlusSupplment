using System;
using System.Collections.Generic;

namespace PlusWebApi.Models;

public partial class TTrukdetail2
{
    public int FId { get; set; }

    public int FTrukhdid { get; set; }

    public int FInvenhdid { get; set; }

    public string FPono { get; set; } = null!;

    public int FPcs { get; set; }

    public double FWeight { get; set; }

    public string FPallet { get; set; } = null!;

    public string FAshipper { get; set; } = null!;

    public Guid Rowguid { get; set; }
}
