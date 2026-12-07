using System;
using System.Collections.Generic;

namespace PlusWebApi.Models;

public partial class TWebShipment
{
    public int FId { get; set; }

    public int FCenterId { get; set; }

    public string FStatus { get; set; } = null!;

    public string FModelNo { get; set; } = null!;

    public string FHblNo { get; set; } = null!;

    public string FTblNo { get; set; } = null!;

    public string FPoNo { get; set; } = null!;

    public int FQty { get; set; }

    public DateTime? FEtdMega { get; set; }

    public DateTime? FEtaMega { get; set; }

    public DateTime? FEtaSams { get; set; }

    public string FRemark { get; set; } = null!;

    public Guid Rowguid { get; set; }
}
