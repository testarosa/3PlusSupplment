using System;
using System.Collections.Generic;

namespace PlusWebApi.Models;

public partial class TCompany
{
    public int FId { get; set; }

    public int FFfbmsid { get; set; }

    public string FSname { get; set; } = null!;

    public string FFname { get; set; } = null!;

    public string FAddr { get; set; } = null!;

    public string FCity { get; set; } = null!;

    public string FState { get; set; } = null!;

    public string FZipCode { get; set; } = null!;

    public string FCountry { get; set; } = null!;

    public string FSmanId { get; set; } = null!;

    public double FCreditLimit { get; set; }

    public int FTerms { get; set; }

    public string FIrsno { get; set; } = null!;

    public string FIrstype { get; set; } = null!;

    public double FOihchg { get; set; }

    public double FAihchg { get; set; }

    public string FInActive { get; set; } = null!;

    public string FCreditHold { get; set; } = null!;

    public string FOtherFlag1 { get; set; } = null!;

    public string FOtherFlag2 { get; set; } = null!;

    public string FOtherFlag3 { get; set; } = null!;

    public string FOtherFlag4 { get; set; } = null!;

    public string FOtherFlag5 { get; set; } = null!;

    public string FBondNo { get; set; } = null!;

    public string FIatano { get; set; } = null!;

    public string FAccountNo { get; set; } = null!;

    public string FOirefPrefix { get; set; } = null!;

    public string FOirefNo { get; set; } = null!;

    public string FOorefPrefix { get; set; } = null!;

    public string FOorefNo { get; set; } = null!;

    public string FAirefPrefix { get; set; } = null!;

    public string FAirefNo { get; set; } = null!;

    public string FAorefPrefix { get; set; } = null!;

    public string FAorefNo { get; set; } = null!;

    public string FAohawbPreFix { get; set; } = null!;

    public string FAohawbNo { get; set; } = null!;

    public string FOohblpreFix { get; set; } = null!;

    public string FOohblno { get; set; } = null!;

    public string FWhrcptPreFix { get; set; } = null!;

    public string FWhrcptNo { get; set; } = null!;

    public string FSchdbNo { get; set; } = null!;

    public string FDelfname { get; set; } = null!;

    public string FDeladdr { get; set; } = null!;

    public string FDelcity { get; set; } = null!;

    public string FDelstate { get; set; } = null!;

    public string FDelzipCode { get; set; } = null!;

    public string FDelcountry { get; set; } = null!;

    public string FU1id { get; set; } = null!;

    public DateTime? FU1date { get; set; }

    public string FU2id { get; set; } = null!;

    public DateTime? FU2date { get; set; }

    public string FLocalName { get; set; } = null!;

    public string FLocalAddr { get; set; } = null!;

    public int FPimsid { get; set; }

    public string FPimstype { get; set; } = null!;

    public int FPimsrparty { get; set; }

    public string FPimscntry { get; set; } = null!;

    public string FAllowemail { get; set; } = null!;

    public string FSaddr { get; set; } = null!;

    public string FScity { get; set; } = null!;

    public string FSstate { get; set; } = null!;

    public string FSzipCode { get; set; } = null!;

    public string FScountry { get; set; } = null!;

    public string FPoa { get; set; } = null!;

    public DateTime? FPoaexpire { get; set; }

    public string FPoamemo { get; set; } = null!;

    public string FPassportCntry { get; set; } = null!;

    public DateTime? FPassportDob { get; set; }

    public string FBondActivity { get; set; } = null!;

    public string FBondType { get; set; } = null!;

    public Guid Rowguid { get; set; }
}
