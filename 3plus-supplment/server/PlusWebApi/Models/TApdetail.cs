using System;
using System.Collections.Generic;

namespace PlusWebApi.Models;

public partial class TApdetail
{
    public int FId { get; set; }

    public int FAphdid { get; set; }

    public string FStbname { get; set; } = null!;

    public int FStbid { get; set; }

    public string FBillingCode { get; set; } = null!;

    public string FDescription { get; set; } = null!;

    public double FAmount { get; set; }

    public DateTime? FPostDate { get; set; }

    public double FExpAmount { get; set; }

    public Guid Rowguid { get; set; }
}
