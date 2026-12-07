using System;
using System.Collections.Generic;

namespace PlusWebApi.Models;

public partial class TSecuritygrant
{
    public int FId { get; set; }

    public int FGroupId { get; set; }

    public int FTaskId { get; set; }

    public string FAttrRead { get; set; } = null!;

    public string FAttrAdd { get; set; } = null!;

    public string FAttrEdit { get; set; } = null!;

    public string FAttrDel { get; set; } = null!;

    public Guid Rowguid { get; set; }
}
