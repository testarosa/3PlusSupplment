using System;
using System.Collections.Generic;

namespace PlusWebApi.Models;

public partial class TDocdt
{
    public int FId { get; set; }

    public int FDocHdid { get; set; }

    public string FSubject { get; set; } = null!;

    public string FEditingBy { get; set; } = null!;

    public DateTime? FEditingDateTime { get; set; }

    public int FLastSent { get; set; }

    public string FU1id { get; set; } = null!;

    public DateTime? FU1date { get; set; }

    public string FU2id { get; set; } = null!;

    public DateTime? FU2date { get; set; }

    public Guid Rowguid { get; set; }
}
