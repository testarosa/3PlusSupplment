using System;
using System.Collections.Generic;

namespace PlusWebApi.Models;

public partial class TPickupinfo
{
    public int FId { get; set; }

    public string FTbname { get; set; } = null!;

    public int FTbid { get; set; }

    public string FTruckingco { get; set; } = null!;

    public string FTruckingaddr { get; set; } = null!;

    public string FPickupref { get; set; } = null!;

    public string FPickupdate { get; set; } = null!;

    public string FPickupat { get; set; } = null!;

    public string FPickupaddr { get; set; } = null!;

    public string FDeliveryref { get; set; } = null!;

    public string FDeliverydate { get; set; } = null!;

    public string FDeliveryto { get; set; } = null!;

    public string FDeliveryaddr { get; set; } = null!;

    public string FBillto { get; set; } = null!;

    public string FBilladdr { get; set; } = null!;

    public string FRemark { get; set; } = null!;

    public string FAppointment { get; set; } = null!;

    public string FAppointmentdate { get; set; } = null!;

    public Guid Rowguid { get; set; }
}
