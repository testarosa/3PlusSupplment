using System;
using System.Collections.Generic;

namespace PlusWebApi.Models;

public partial class TIftman
{
    public int FId { get; set; }

    public string FTbname { get; set; } = null!;

    public int FTbid { get; set; }

    public string FAction { get; set; } = null!;

    public string FSender { get; set; } = null!;

    public string FReceiver { get; set; } = null!;

    public string FCustomerCode { get; set; } = null!;

    public string FShowCharge { get; set; } = null!;

    public string FStatus { get; set; } = null!;

    public string FU1id { get; set; } = null!;

    public DateTime? FU1date { get; set; }

    public DateTime? FRequested { get; set; }

    public string FIccontrolNo { get; set; } = null!;

    public Guid Rowguid { get; set; }
}
