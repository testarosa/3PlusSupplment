using System;
using System.Collections.Generic;

namespace PlusWebApi.Models;

public partial class TEdiachd
{
    public int FId { get; set; }

    public int FInvoId { get; set; }

    public string FInvoNo { get; set; } = null!;

    public int FCustId { get; set; }

    public string FCustNo { get; set; } = null!;

    public string FInvoType { get; set; } = null!;

    public DateTime? FInvoDate { get; set; }

    public DateTime? FDueDate { get; set; }

    public double FAmount { get; set; }

    public string FLotNo { get; set; } = null!;

    public string FRefNo { get; set; } = null!;

    public string FTerms { get; set; } = null!;

    public string FCompanyNo { get; set; } = null!;

    public string FCompanyBranch { get; set; } = null!;

    public DateTime? FInvoPostDate { get; set; }

    public DateTime? FPostDate { get; set; }

    public string FPostId { get; set; } = null!;

    public DateTime? FEdiDate { get; set; }

    public string FEdiId { get; set; } = null!;

    public Guid Rowguid { get; set; }
}
