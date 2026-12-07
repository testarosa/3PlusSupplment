using System;
using System.Collections.Generic;

namespace PlusWebApi.Models;

public partial class TCodeairline
{
    public int FId { get; set; }

    public string FName { get; set; } = null!;

    public string FCountry { get; set; } = null!;

    public string FPrefix { get; set; } = null!;

    public string FAbbr { get; set; } = null!;

    public int FCompanyId { get; set; }

    public string FNextBlno { get; set; } = null!;

    public string FEndBlno { get; set; } = null!;

    public string FAccountNo { get; set; } = null!;

    public double FAefscrate { get; set; }

    public double FAesscrate { get; set; }

    public double FAefscmin { get; set; }

    public double FAesscmin { get; set; }

    public Guid Rowguid { get; set; }
}
