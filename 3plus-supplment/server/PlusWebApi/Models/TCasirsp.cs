using System;
using System.Collections.Generic;

namespace PlusWebApi.Models;

public partial class TCasirsp
{
    public int FId { get; set; }

    public string FSid { get; set; } = null!;

    public string FResponse { get; set; } = null!;

    public DateTime? FU1date { get; set; }

    public DateTime? FRspDate { get; set; }

    public Guid Rowguid { get; set; }
}
