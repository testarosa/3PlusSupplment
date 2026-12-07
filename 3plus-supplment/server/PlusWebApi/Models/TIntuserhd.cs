using System;
using System.Collections.Generic;

namespace PlusWebApi.Models;

public partial class TIntuserhd
{
    public int FId { get; set; }

    public string FUserName { get; set; } = null!;

    public string FPassword { get; set; } = null!;

    public string FUserType { get; set; } = null!;

    public Guid Rowguid { get; set; }
}
