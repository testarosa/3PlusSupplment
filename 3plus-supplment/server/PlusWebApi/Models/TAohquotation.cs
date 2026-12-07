using System;
using System.Collections.Generic;

namespace PlusWebApi.Models;

public partial class TAohquotation
{
    public int FId { get; set; }

    public string FQuoteNo { get; set; } = null!;

    public int FCustomer { get; set; }

    public int FAgent { get; set; }

    public string FCommodity { get; set; } = null!;

    public string FPlofrec { get; set; } = null!;

    public string FPlofdel { get; set; } = null!;

    public int FLcode { get; set; }

    public string FLoadingPort { get; set; } = null!;

    public int FDcode { get; set; }

    public string FDisCharge { get; set; } = null!;

    public string FFinalDest { get; set; } = null!;

    public double FPkgs { get; set; }

    public string FPunit { get; set; } = null!;

    public double FCbm { get; set; }

    public double FKgs { get; set; }

    public double FLbs { get; set; }

    public DateTime? FQuoteDate { get; set; }

    public string FSmanId { get; set; } = null!;

    public string FOperator { get; set; } = null!;

    public string FMoveType { get; set; } = null!;

    public string FServiceType { get; set; } = null!;

    public DateTime? FValidityDate { get; set; }

    public string FOchargeDesc1 { get; set; } = null!;

    public string FOchargeDesc2 { get; set; } = null!;

    public string FOchargeDesc3 { get; set; } = null!;

    public string FOchargeDesc4 { get; set; } = null!;

    public string FOchargeDesc5 { get; set; } = null!;

    public string FOchargeDesc6 { get; set; } = null!;

    public double FOchargeAmt1 { get; set; }

    public double FOchargeAmt2 { get; set; }

    public double FOchargeAmt3 { get; set; }

    public double FOchargeAmt4 { get; set; }

    public double FOchargeAmt5 { get; set; }

    public double FOchargeAmt6 { get; set; }

    public string FRemark { get; set; } = null!;

    public string FRemark2 { get; set; } = null!;

    public string FU1id { get; set; } = null!;

    public DateTime? FU1date { get; set; }

    public string FU2id { get; set; } = null!;

    public DateTime? FU2date { get; set; }

    public string FFreeFormChk { get; set; } = null!;

    public string FFreeFormText { get; set; } = null!;

    public string FRateQuoteText { get; set; } = null!;

    public Guid Rowguid { get; set; }
}
