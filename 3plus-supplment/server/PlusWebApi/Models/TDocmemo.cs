using System;
using System.Collections.Generic;

namespace PlusWebApi.Models;

public partial class TDocmemo
{
    public int FId { get; set; }

    public int FDocDtid { get; set; }

    public int FMemoType { get; set; }

    public int FSeqNo { get; set; }

    public string FMemo { get; set; } = null!;

    public Guid Rowguid { get; set; }
}
