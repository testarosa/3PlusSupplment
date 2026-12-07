using System;
using System.Collections.Generic;

namespace PlusWebApi.Models;

public partial class TMemo
{
    public int FId { get; set; }

    public string FTbname { get; set; } = null!;

    public int FTbid { get; set; }

    public string FMemoType { get; set; } = null!;

    public string FTitle { get; set; } = null!;

    public string FContents { get; set; } = null!;

    public string FU1id { get; set; } = null!;

    public DateTime? FU1date { get; set; }

    public string FU2id { get; set; } = null!;

    public DateTime? FU2date { get; set; }

    public Guid Rowguid { get; set; }
}
