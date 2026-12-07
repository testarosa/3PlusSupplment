using System;
using System.Collections.Generic;

namespace PlusWebApi.Models;

public partial class TCodecharge
{
    public string FCode { get; set; } = null!;

    public string FDescription { get; set; } = null!;

    public string FGlno { get; set; } = null!;

    public string FAr { get; set; } = null!;

    public string FAp { get; set; } = null!;

    public string FCrdb { get; set; } = null!;

    public string FOi { get; set; } = null!;

    public string FOo { get; set; } = null!;

    public string FAi { get; set; } = null!;

    public string FAo { get; set; } = null!;

    public string FGeneral { get; set; } = null!;

    public string FAgent { get; set; } = null!;

    public string FOimdefault { get; set; } = null!;

    public string FOihdefault { get; set; } = null!;

    public string FAimdefault { get; set; } = null!;

    public string FAihdefault { get; set; } = null!;

    public string FOomdefault { get; set; } = null!;

    public string FOohdefault { get; set; } = null!;

    public string FAomdefault { get; set; } = null!;

    public string FAohdefault { get; set; } = null!;

    public string FRcode { get; set; } = null!;

    public string FCurrency { get; set; } = null!;

    public string FCodeFs30 { get; set; } = null!;

    public string FApglno { get; set; } = null!;

    public string FCrdbglno { get; set; } = null!;

    public string FOther { get; set; } = null!;

    public Guid Rowguid { get; set; }
}
