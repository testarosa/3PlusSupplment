using System;
using System.Collections.Generic;

namespace PlusWebApi.Models;

public partial class TOihacct
{
    public int FId { get; set; }

    public int FOihblid { get; set; }

    public string FChgCode { get; set; } = null!;

    public string FDescription { get; set; } = null!;

    public double FPreCost { get; set; }

    public double FPreRevenue { get; set; }

    public double FColCost { get; set; }

    public double FColRevenue { get; set; }

    public string FAgentShow { get; set; } = null!;

    public string FAmslinkUserId { get; set; } = null!;

    public int FAmslinkId { get; set; }

    public DateTime? FAmslinkDate { get; set; }

    public Guid Rowguid { get; set; }
}
