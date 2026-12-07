using System;
using System.Collections.Generic;

namespace PlusWebApi.Models;

public partial class TAutochgdetail
{
    public int FId { get; set; }

    public int FHdid { get; set; }

    public string FOrigin { get; set; } = null!;

    public int FOriginAgentId { get; set; }

    public string FChgCode { get; set; } = null!;

    public string FChgType { get; set; } = null!;

    public double FMinCharge { get; set; }

    public double FLevel1 { get; set; }

    public double FRate1 { get; set; }

    public double FLevel2 { get; set; }

    public double FRate2 { get; set; }

    public double FLevel3 { get; set; }

    public double FRate3 { get; set; }

    public double FLevel4 { get; set; }

    public double FRate4 { get; set; }

    public double FLevel5 { get; set; }

    public double FRate5 { get; set; }

    public double FLevel6 { get; set; }

    public double FRate6 { get; set; }

    public double FLevel7 { get; set; }

    public double FRate7 { get; set; }

    public double FLevel8 { get; set; }

    public double FRate8 { get; set; }

    public Guid Rowguid { get; set; }
}
