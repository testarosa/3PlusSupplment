using System;
using System.Collections.Generic;

namespace PlusWebApi.Models;

public partial class TCaparty
{
    public int FId { get; set; }

    public string FTbname { get; set; } = null!;

    public int FTbid { get; set; }

    public string FType { get; set; } = null!;

    public string FName { get; set; } = null!;

    public string FIdbySndr { get; set; } = null!;

    public string FIdbyRcvr { get; set; } = null!;

    public string FAddr1 { get; set; } = null!;

    public string FAddr2 { get; set; } = null!;

    public string FCity { get; set; } = null!;

    public string FState { get; set; } = null!;

    public string FZip { get; set; } = null!;

    public string FCountry { get; set; } = null!;

    public string FLocCode { get; set; } = null!;

    public string FCfunc { get; set; } = null!;

    public string FCname { get; set; } = null!;

    public string FCem { get; set; } = null!;

    public string FCte { get; set; } = null!;

    public string FCfx { get; set; } = null!;

    public Guid Rowguid { get; set; }
}
