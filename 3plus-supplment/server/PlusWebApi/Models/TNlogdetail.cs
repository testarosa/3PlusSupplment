using System;
using System.Collections.Generic;

namespace PlusWebApi.Models;

public partial class TNlogdetail
{
    public int FIdex { get; set; }

    public int FLogHdid { get; set; }

    public string FRecipient { get; set; } = null!;

    public string FRecCompanyName { get; set; } = null!;

    public int FRecCompanyId { get; set; }

    public string FRecNo { get; set; } = null!;

    public int FRepeatCount { get; set; }

    public string FState { get; set; } = null!;

    public DateTime? FPostDate { get; set; }

    public string FStype { get; set; } = null!;

    public string FCoverPage { get; set; } = null!;

    public int FSdeid { get; set; }

    public Guid Rowguid { get; set; }
}
