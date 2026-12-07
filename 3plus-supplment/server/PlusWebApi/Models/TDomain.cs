using System;
using System.Collections.Generic;

namespace PlusWebApi.Models;

public partial class TDomain
{
    public int FId { get; set; }

    public string FTbname { get; set; } = null!;

    public int FTbid { get; set; }

    public string FRefno { get; set; } = null!;

    public string FMblno { get; set; } = null!;

    public string FHblno { get; set; } = null!;

    public string FVessel { get; set; } = null!;

    public string FLoadingport { get; set; } = null!;

    public string FDischargeport { get; set; } = null!;

    public DateTime? FEta { get; set; }

    public DateTime? FEtd { get; set; }

    public string FCfslocation { get; set; } = null!;

    public string FItno { get; set; } = null!;

    public string FTruckingco { get; set; } = null!;

    public DateTime? FDeliverydate { get; set; }

    public string FDeliveryto { get; set; } = null!;

    public string FDeliveryaddr { get; set; } = null!;

    public string FCommodity { get; set; } = null!;

    public double FPkgs { get; set; }

    public string FPunit { get; set; } = null!;

    public double FKgs { get; set; }

    public double FLbs { get; set; }

    public double FCbm { get; set; }

    public string FPpcc { get; set; } = null!;

    public string FRemark { get; set; } = null!;

    public string FCarrier { get; set; } = null!;

    public int FCustomer { get; set; }

    public string FU1id { get; set; } = null!;

    public DateTime? FU1date { get; set; }

    public string FU2id { get; set; } = null!;

    public DateTime? FU2date { get; set; }

    public Guid Rowguid { get; set; }
}
