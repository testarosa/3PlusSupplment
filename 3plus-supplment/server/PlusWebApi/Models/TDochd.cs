using System;
using System.Collections.Generic;

namespace PlusWebApi.Models;

public partial class TDochd
{
    public int FId { get; set; }

    public string FSubject { get; set; } = null!;

    public string FAssignedUserId { get; set; } = null!;

    public int FDefaultToId { get; set; }

    public string FConfirmedBy { get; set; } = null!;

    public DateTime? FConfirmedDateTime { get; set; }

    public string FSentBy { get; set; } = null!;

    public int FSentType { get; set; }

    public DateTime? FSentDateTime { get; set; }

    public int FStatus { get; set; }

    public int FDocLevel { get; set; }

    public string FU1id { get; set; } = null!;

    public DateTime? FU1date { get; set; }

    public string FU2id { get; set; } = null!;

    public DateTime? FU2date { get; set; }

    public Guid Rowguid { get; set; }
}
