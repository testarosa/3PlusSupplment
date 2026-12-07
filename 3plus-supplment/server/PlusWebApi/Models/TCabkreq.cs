using System;
using System.Collections.Generic;

namespace PlusWebApi.Models;

public partial class TCabkreq
{
    public int FId { get; set; }

    public int FOomid { get; set; }

    public string FSid { get; set; } = null!;

    public string FAction { get; set; } = null!;

    public DateTime? FPickupDate { get; set; }

    public DateTime? FDeliverDate { get; set; }

    public string FScac { get; set; } = null!;

    public string FSvcType { get; set; } = null!;

    public string FExpDeclare { get; set; } = null!;

    public string FSplited { get; set; } = null!;

    public string FCargoNature { get; set; } = null!;

    public string FSpecialHandle { get; set; } = null!;

    public string FContactName { get; set; } = null!;

    public string FContactEm { get; set; } = null!;

    public string FContactTe { get; set; } = null!;

    public string FContactFx { get; set; } = null!;

    public string FReefer { get; set; } = null!;

    public double FCel { get; set; }

    public double FFah { get; set; }

    public int FHumidity { get; set; }

    public string FCallSign { get; set; } = null!;

    public string FRemark { get; set; } = null!;

    public string FU1id { get; set; } = null!;

    public DateTime? FU1date { get; set; }

    public DateTime? FRequested { get; set; }

    public string FDeclineCode { get; set; } = null!;

    public string FPlorcode { get; set; } = null!;

    public string FPlorname { get; set; } = null!;

    public string FPlodcode { get; set; } = null!;

    public string FPlodname { get; set; } = null!;

    public string FStatus { get; set; } = null!;

    public string FIccontrolNo { get; set; } = null!;

    public Guid Rowguid { get; set; }
}
