using System;
using System.Collections.Generic;

namespace PlusWebApi.Models;

public partial class TCodecountry
{
    public string FCountryName { get; set; } = null!;

    public string FUscode { get; set; } = null!;

    public string FIsocode { get; set; } = null!;

    public Guid Rowguid { get; set; }
}
