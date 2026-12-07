using System;
using System.Collections.Generic;

namespace PlusWebApi.Models;

public partial class TSitelog
{
    public int FId { get; set; }

    public int FSiteType { get; set; }

    public string FUserId { get; set; } = null!;

    public string FTitle { get; set; } = null!;

    public DateTime? FPostDate { get; set; }
}
