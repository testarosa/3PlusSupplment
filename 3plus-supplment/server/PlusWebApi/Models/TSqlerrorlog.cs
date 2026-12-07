using System;
using System.Collections.Generic;

namespace PlusWebApi.Models;

public partial class TSqlerrorlog
{
    public int FId { get; set; }

    public DateTime? FPostDate { get; set; }

    public string FUserId { get; set; } = null!;

    public string FDescription { get; set; } = null!;

    public Guid Rowguid { get; set; }
}
