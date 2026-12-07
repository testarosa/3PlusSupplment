using System;
using System.Collections.Generic;

namespace PlusWebApi.Models;

public partial class TMergehistory
{
    public int FId { get; set; }

    public int FFromId { get; set; }

    public string FFromName { get; set; } = null!;

    public int FToId { get; set; }

    public string FToName { get; set; } = null!;

    public DateTime? FActionDate { get; set; }

    public string FOptions { get; set; } = null!;

    public string FMemo { get; set; } = null!;

    public string FU1id { get; set; } = null!;

    public DateTime? FU1date { get; set; }

    public string FU2id { get; set; } = null!;

    public DateTime? FU2date { get; set; }
}
