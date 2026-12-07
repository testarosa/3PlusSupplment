using System;
using System.Collections.Generic;

namespace PlusWebApi.Models;

public partial class TCompanybroker
{
    public int FId { get; set; }

    public int FCompanyId { get; set; }

    public int FBrokerId { get; set; }

    public string FBrokerName { get; set; } = null!;

    public string FBrokerAddress { get; set; } = null!;

    public string FDestination { get; set; } = null!;

    public string FContact { get; set; } = null!;

    public string FPhone { get; set; } = null!;

    public string FFax { get; set; } = null!;

    public string FEmail { get; set; } = null!;

    public Guid Rowguid { get; set; }
}
