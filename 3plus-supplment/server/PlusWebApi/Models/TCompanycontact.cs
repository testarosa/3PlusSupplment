using System;
using System.Collections.Generic;

namespace PlusWebApi.Models;

public partial class TCompanycontact
{
    public int FId { get; set; }

    public int FCompanyId { get; set; }

    public string FContact { get; set; } = null!;

    public string FDept { get; set; } = null!;

    public string FPhone { get; set; } = null!;

    public string FFax { get; set; } = null!;

    public string FEmail { get; set; } = null!;

    public string FPrimary { get; set; } = null!;

    public string FEvent { get; set; } = null!;

    public Guid Rowguid { get; set; }
}
