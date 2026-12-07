using System;
using System.Collections.Generic;

namespace PlusWebApi.Models;

public partial class TCodecurrency
{
    public int FId { get; set; }

    public string FCurrency { get; set; } = null!;

    public string FCountry { get; set; } = null!;

    public Guid Rowguid { get; set; }
}
