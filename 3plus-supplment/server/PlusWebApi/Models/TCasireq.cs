using System;
using System.Collections.Generic;

namespace PlusWebApi.Models;

public partial class TCasireq
{
    public int FId { get; set; }

    public int FOomid { get; set; }

    public string FSid { get; set; } = null!;

    public string FAction { get; set; } = null!;

    public string FCallSign { get; set; } = null!;

    public string FLcno { get; set; } = null!;

    public DateTime? FLcissue { get; set; }

    public DateTime? FLcexpire { get; set; }

    public string FCurCountry { get; set; } = null!;

    public string FCurrency { get; set; } = null!;

    public DateTime? FBldate { get; set; }

    public string FSpecialHandle { get; set; } = null!;

    public double FTotalKgs { get; set; }

    public double FTotalLbs { get; set; }

    public double FTotalCbm { get; set; }

    public double FTotalCft { get; set; }

    public int FBlcopy { get; set; }

    public int FBloriginal { get; set; }

    public int FSeaWayBill { get; set; }

    public int FDraftBl { get; set; }

    public string FRemark { get; set; } = null!;

    public string FU1id { get; set; } = null!;

    public DateTime? FU1date { get; set; }

    public DateTime? FRequested { get; set; }

    public string FContactName { get; set; } = null!;

    public string FContactEm { get; set; } = null!;

    public string FContactTe { get; set; } = null!;

    public string FContactFx { get; set; } = null!;

    public int FHbl { get; set; }

    public int FBlcopy2 { get; set; }

    public int FBloriginal2 { get; set; }

    public int FSeaWayBill2 { get; set; }

    public string FPlorcode { get; set; } = null!;

    public string FPlorname { get; set; } = null!;

    public string FPlodcode { get; set; } = null!;

    public string FPlodname { get; set; } = null!;

    public string FStatus { get; set; } = null!;

    public string FIccontrolNo { get; set; } = null!;

    public Guid Rowguid { get; set; }
}
