using System;
using System.Collections.Generic;

namespace PlusWebApi.Models;

public partial class TCompanygroup
{
    public int FCompanyId { get; set; }

    public string FGroupId { get; set; } = null!;

    public Guid Rowguid { get; set; }
}
