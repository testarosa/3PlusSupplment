using System;
using System.Collections.Generic;

namespace PlusWebApi.Models;

public partial class TCodeothertype
{
    public string FType { get; set; } = null!;

    public string FDescription { get; set; } = null!;

    public string FOtherPrefix { get; set; } = null!;

    public string FOtherNo { get; set; } = null!;

    public Guid Rowguid { get; set; }
}
