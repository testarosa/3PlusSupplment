using System;
using System.Collections.Generic;

namespace PlusWebApi.Models;

public partial class TBatchdetail
{
    public int FId { get; set; }

    public int FHdid { get; set; }

    public string FSubtitle { get; set; } = null!;

    public string FT0 { get; set; } = null!;

    public string FCc { get; set; } = null!;

    public string FBcc { get; set; } = null!;

    public string FBody { get; set; } = null!;

    public string FAttach { get; set; } = null!;

    public string FWrittenby { get; set; } = null!;

    public DateTime? FWrittendate { get; set; }

    public Guid Rowguid { get; set; }
}
