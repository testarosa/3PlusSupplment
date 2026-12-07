using System;
using System.Collections.Generic;

namespace PlusWebApi.Models;

public partial class TBatchmainhd
{
    public int FId { get; set; }

    public DateTime? FPostDate { get; set; }

    public int FTo { get; set; }

    public string FBy { get; set; } = null!;

    public string FSent { get; set; } = null!;

    public string FU1id { get; set; } = null!;

    public DateTime? FU1date { get; set; }

    public string FU2id { get; set; } = null!;

    public DateTime? FU2date { get; set; }

    public Guid Rowguid { get; set; }
}
