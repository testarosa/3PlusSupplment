using System;
using System.Collections.Generic;

namespace PlusWebApi.Models;

public partial class TCodegroup
{
    public string FGroupId { get; set; } = null!;

    public string FGroupName { get; set; } = null!;

    public Guid Rowguid { get; set; }
}
