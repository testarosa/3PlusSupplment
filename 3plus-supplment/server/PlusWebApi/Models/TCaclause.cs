using System;
using System.Collections.Generic;

namespace PlusWebApi.Models;

public partial class TCaclause
{
    public int FId { get; set; }

    public string FTbname { get; set; } = null!;

    public int FTbid { get; set; }

    public string FCode { get; set; } = null!;

    public string FText { get; set; } = null!;

    public int FSeqNo { get; set; }

    public Guid Rowguid { get; set; }
}
