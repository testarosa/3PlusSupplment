using System;
using System.Collections.Generic;

namespace PlusWebApi.Models;

public partial class TCodebranchbank
{
    public int FId { get; set; }

    public int FBankId { get; set; }

    public string FBranch { get; set; } = null!;

    public string FNextCheckNo { get; set; } = null!;

    public string FEndCheckNo { get; set; } = null!;

    public Guid Rowguid { get; set; }
}
