using System;
using System.Collections.Generic;

namespace PlusWebApi.Models;

public partial class Invoice
{
    public string CompanyName { get; set; } = null!;

    public int Id { get; set; }

    public int InvoiceId { get; set; }

    public string Branch { get; set; } = null!;

    public DateTime? PostDate { get; set; }

    public string InvoiceNumber { get; set; } = null!;

    public string Mblnumber { get; set; } = null!;

    public double Total { get; set; }

    public string BillingCode { get; set; } = null!;

    public string Description { get; set; } = null!;

    public double Amount { get; set; }
}
