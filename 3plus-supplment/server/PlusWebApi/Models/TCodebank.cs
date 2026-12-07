using System;
using System.Collections.Generic;

namespace PlusWebApi.Models;

public partial class TCodebank
{
    public int FId { get; set; }

    public string FBankName { get; set; } = null!;

    public string FGlno { get; set; } = null!;

    public string FBankAcc { get; set; } = null!;

    public DateTime? FStDate { get; set; }

    public double FBankBal { get; set; }

    public DateTime? FBendDate { get; set; }

    public double FBendBal { get; set; }

    public double FBendBook { get; set; }

    public string FBank { get; set; } = null!;

    public string FNextCheckNo { get; set; } = null!;

    public string FEndCheckNo { get; set; } = null!;

    public Guid Rowguid { get; set; }
}
