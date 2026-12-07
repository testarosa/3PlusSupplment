using System;
using System.Collections.Generic;

namespace PlusWebApi.Models;

public partial class TBnxbldetail
{
    public int FId { get; set; }

    public string FStbname { get; set; } = null!;

    public int FStbid { get; set; }

    public string FDescription { get; set; } = null!;

    public double FRate { get; set; }

    public double FQty { get; set; }

    public double FAmount { get; set; }

    public double FCod { get; set; }

    public double FAdvances { get; set; }

    public Guid Rowguid { get; set; }
}
