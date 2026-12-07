using System;
using System.Collections.Generic;

namespace PlusWebApi.Models;

public partial class TJourdetail
{
    public int FId { get; set; }

    public int FJourhdid { get; set; }

    public string FGlno { get; set; } = null!;

    public string FDescription { get; set; } = null!;

    public double FDebit { get; set; }

    public double FCredit { get; set; }

    public Guid Rowguid { get; set; }
}
