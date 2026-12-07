using System;
using System.Collections.Generic;

namespace PlusWebApi.Models;

public partial class TCahz
{
    public int FId { get; set; }

    public int FLiid { get; set; }

    public string FUndgno { get; set; } = null!;

    public string FImdgclass { get; set; } = null!;

    public string FHmpage { get; set; } = null!;

    public int FCflashPoint { get; set; }

    public int FFflashPoint { get; set; }

    public string FPackGroup { get; set; } = null!;

    public string FContactName { get; set; } = null!;

    public string FContactPhone { get; set; } = null!;

    public string FProperName { get; set; } = null!;

    public string FPlacard { get; set; } = null!;

    public string FHmcomment { get; set; } = null!;

    public Guid Rowguid { get; set; }
}
