using System;
using System.Collections.Generic;

namespace PlusWebApi.Models;

public partial class TCodevessel
{
    public string FVesselName { get; set; } = null!;

    public string FCountry { get; set; } = null!;

    public string FVesselFlag { get; set; } = null!;

    public string FLloyds { get; set; } = null!;

    public string FVgroup { get; set; } = null!;

    public Guid Rowguid { get; set; }
}
