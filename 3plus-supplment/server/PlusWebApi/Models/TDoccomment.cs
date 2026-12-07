using System;
using System.Collections.Generic;

namespace PlusWebApi.Models;

public partial class TDoccomment
{
    public int FId { get; set; }

    public int FDocLinkId { get; set; }

    public int FDocLinkType { get; set; }

    public int FCtype { get; set; }

    public string FCsubject { get; set; } = null!;

    public string FCmemo { get; set; } = null!;

    public string FU1id { get; set; } = null!;

    public DateTime? FU1date { get; set; }

    public string FU2id { get; set; } = null!;

    public DateTime? FU2date { get; set; }

    public Guid Rowguid { get; set; }
}
