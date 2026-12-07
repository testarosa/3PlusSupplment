using System;
using System.Collections.Generic;

namespace PlusWebApi.Models;

public partial class Vwfreight
{
    public string FreightType { get; set; } = null!;

    public int Id { get; set; }

    public int? HblId { get; set; }

    public string RefNo { get; set; } = null!;

    public string Mblno { get; set; } = null!;

    public string? Hblno { get; set; }

    public string Route { get; set; } = null!;
}
