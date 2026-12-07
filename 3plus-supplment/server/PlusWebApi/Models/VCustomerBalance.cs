using System;
using System.Collections.Generic;

namespace PlusWebApi.Models;

public partial class VCustomerBalance
{
    public int FId { get; set; }

    public string FSname { get; set; } = null!;

    public double FCreditlimit { get; set; }

    public string FSmanid { get; set; } = null!;

    public int? FLastDepositId { get; set; }

    public DateTime? FLastDepositDate { get; set; }

    public double? FLastDepositAmount { get; set; }

    public DateTime? FLastPayId { get; set; }

    public DateTime? FLastPayDate { get; set; }

    public double? FLastPayAmount { get; set; }

    public string? FCurrency { get; set; }

    public double? FAr { get; set; }

    public double? FAp { get; set; }

    public double? FCrDr { get; set; }

    public double? FBalance { get; set; }

    public DateTime? FOihlastActDate { get; set; }

    public DateTime? FOohlastActDate { get; set; }

    public DateTime? FAihlastActDate { get; set; }

    public DateTime? FAohlastActDate { get; set; }
}
