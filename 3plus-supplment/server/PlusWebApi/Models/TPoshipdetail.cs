using System;
using System.Collections.Generic;

namespace PlusWebApi.Models;

public partial class TPoshipdetail
{
    public int FId { get; set; }

    public int FPoshiphdid { get; set; }

    public int FPodetailid { get; set; }

    public int FQty { get; set; }

    public int FPallet { get; set; }

    public string FRemark { get; set; } = null!;

    public Guid Rowguid { get; set; }
}
