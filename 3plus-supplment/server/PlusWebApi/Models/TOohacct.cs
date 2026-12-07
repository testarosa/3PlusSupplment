using System;
using System.Collections.Generic;

namespace PlusWebApi.Models;

public partial class TOohacct
{
    public int FId { get; set; }

    public int FOohblid { get; set; }

    public string FChgCode { get; set; } = null!;

    public string FDescription { get; set; } = null!;

    public double FPreCost { get; set; }

    public double FPreRevenue { get; set; }

    public double FColCost { get; set; }

    public double FColRevenue { get; set; }

    public string FAgentShow { get; set; } = null!;

    public Guid Rowguid { get; set; }
}
