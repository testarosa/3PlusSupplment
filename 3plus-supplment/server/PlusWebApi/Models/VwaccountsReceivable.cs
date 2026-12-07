using System;
using System.Collections.Generic;

namespace PlusWebApi.Models;

public partial class VwaccountsReceivable
{
    public string MoveType { get; set; } = null!;

    public int Id { get; set; }

    public string CompanyName { get; set; } = null!;

    public string RefNo { get; set; } = null!;

    public string Mblno { get; set; } = null!;

    public DateTime? MblpostDate { get; set; }

    public DateTime? PostDate { get; set; }

    public DateTime? InvoicePostDate { get; set; }

    public string InvoiceNo { get; set; } = null!;

    public double InvoiceAmt { get; set; }

    public double PaidAmt { get; set; }
}
