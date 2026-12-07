using System;
using System.Collections.Generic;

namespace PlusWebApi.Models;

public partial class TCabkrsp
{
    public int FId { get; set; }

    public string FSid { get; set; } = null!;

    public string FScac { get; set; } = null!;

    public string FResponse { get; set; } = null!;

    public string FCacname { get; set; } = null!;

    public string FCacem { get; set; } = null!;

    public string FCacte { get; set; } = null!;

    public string FCacfx { get; set; } = null!;

    public string FBookingNo { get; set; } = null!;

    public DateTime? FEtd { get; set; }

    public DateTime? FEta { get; set; }

    public DateTime? FCutoffDate { get; set; }

    public DateTime? FPickupDate { get; set; }

    public DateTime? FDeliverDate { get; set; }

    public string FSvcType { get; set; } = null!;

    public string FPlorcode { get; set; } = null!;

    public string FPlorname { get; set; } = null!;

    public string FPlorcountry { get; set; } = null!;

    public string FPolcode { get; set; } = null!;

    public string FPolname { get; set; } = null!;

    public string FPolcountry { get; set; } = null!;

    public string FPodcode { get; set; } = null!;

    public string FPodname { get; set; } = null!;

    public string FPodcountry { get; set; } = null!;

    public string FPlodcode { get; set; } = null!;

    public string FPlodname { get; set; } = null!;

    public string FPlodcountry { get; set; } = null!;

    public string FSpecialHandle { get; set; } = null!;

    public string FReefer { get; set; } = null!;

    public double FCel { get; set; }

    public double FFah { get; set; }

    public int FHumidity { get; set; }

    public string FVesselName { get; set; } = null!;

    public string FLloyds { get; set; } = null!;

    public string FCallSign { get; set; } = null!;

    public string FVoyage { get; set; } = null!;

    public string FRemark { get; set; } = null!;

    public DateTime? FU1date { get; set; }

    public DateTime? FRspDate { get; set; }

    public Guid Rowguid { get; set; }
}
