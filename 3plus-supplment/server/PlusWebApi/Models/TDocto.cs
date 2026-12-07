using System;
using System.Collections.Generic;

namespace PlusWebApi.Models;

public partial class TDocto
{
    public int FId { get; set; }

    public int FDocHdid { get; set; }

    public int FContactId { get; set; }

    public string FContactName { get; set; } = null!;

    public int FContactCompanyId { get; set; }

    public string FContactCompanyName { get; set; } = null!;

    public string FContactCompanyAddress { get; set; } = null!;

    public string FEmail { get; set; } = null!;

    public string FFaxNumber { get; set; } = null!;

    public string FOtherNumber1 { get; set; } = null!;

    public string FOtherNumber2 { get; set; } = null!;

    public string FOtherNumber3 { get; set; } = null!;

    public int FSendType { get; set; }

    public Guid Rowguid { get; set; }
}
