using System;
using System.Collections.Generic;

namespace PlusWebApi.Models;

public partial class TCodeglno
{
    public int FId { get; set; }

    public string FGlno { get; set; } = null!;

    public string FGltype { get; set; } = null!;

    public string FGlgroup { get; set; } = null!;

    public string FGlsubGroup { get; set; } = null!;

    public string FGldescription { get; set; } = null!;

    public string FLocaltax { get; set; } = null!;

    public string FInactive { get; set; } = null!;

    public Guid Rowguid { get; set; }
}
