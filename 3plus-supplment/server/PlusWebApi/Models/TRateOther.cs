using System;
using System.Collections.Generic;

namespace PlusWebApi.Models;

public partial class TRateOther
{
    public int FId { get; set; }

    public int FCustomerId { get; set; }

    public string FAirOcean { get; set; } = null!;

    public string FPreCollect { get; set; } = null!;

    public string FChargeCode { get; set; } = null!;

    public string FDescription { get; set; } = null!;

    public double FMinimum { get; set; }

    public double FRate { get; set; }

    public string FCurrency { get; set; } = null!;

    public string FUnit { get; set; } = null!;

    public string FRemark { get; set; } = null!;

    public string FUser { get; set; } = null!;

    public DateTime? FDate { get; set; }

    public Guid Rowguid { get; set; }
}
