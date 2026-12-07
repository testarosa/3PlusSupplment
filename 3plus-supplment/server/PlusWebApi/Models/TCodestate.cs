using System;
using System.Collections.Generic;

namespace PlusWebApi.Models;

public partial class TCodestate
{
    public string FCode { get; set; } = null!;

    public string FStateName { get; set; } = null!;

    public string FCountry { get; set; } = null!;

    public Guid Rowguid { get; set; }
}
