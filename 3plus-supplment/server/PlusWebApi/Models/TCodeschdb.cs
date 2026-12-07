using System;
using System.Collections.Generic;

namespace PlusWebApi.Models;

public partial class TCodeschdb
{
    public string FCode { get; set; } = null!;

    public string FLdescription { get; set; } = null!;

    public string FSdescription { get; set; } = null!;

    public string FUnit1 { get; set; } = null!;

    public string FUnit2 { get; set; } = null!;

    public Guid Rowguid { get; set; }
}
