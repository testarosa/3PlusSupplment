using System;
using System.Collections.Generic;

namespace PlusWebApi.Models;

public partial class TCodesman
{
    public string FSmanId { get; set; } = null!;

    public string FSmanName { get; set; } = null!;

    public string FSmanGroup { get; set; } = null!;

    public Guid Rowguid { get; set; }
}
