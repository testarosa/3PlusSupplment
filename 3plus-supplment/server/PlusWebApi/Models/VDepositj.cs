using System;
using System.Collections.Generic;

namespace PlusWebApi.Models;

public partial class VDepositj
{
    public DateTime? FInvDate { get; set; }

    public string FInvNo { get; set; } = null!;

    public double FInvAmt { get; set; }

    public double FPaidAmt { get; set; }

    public int FBillto { get; set; }

    public int FTbid { get; set; }

    public string FTbname { get; set; } = null!;

    public string FStbname { get; set; } = null!;

    public string FGlno { get; set; } = null!;

    public string FDescription { get; set; } = null!;

    public string? FBlno { get; set; }

    public string? FRefno { get; set; }
}
