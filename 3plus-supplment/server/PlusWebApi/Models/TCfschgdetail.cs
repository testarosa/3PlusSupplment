using System;
using System.Collections.Generic;

namespace PlusWebApi.Models;

public partial class TCfschgdetail
{
    public int FId { get; set; }

    public int FHdid { get; set; }

    public int FDestination { get; set; }

    public int FFinalWhse { get; set; }

    public int FCompany { get; set; }

    public double FCostRate { get; set; }

    public double FChargeRate { get; set; }

    public Guid Rowguid { get; set; }
}
