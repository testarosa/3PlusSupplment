using System;
using System.Collections.Generic;

namespace PlusWebApi.Models;

public partial class TPohd
{
    public int FId { get; set; }

    public int FCustomer { get; set; }

    public int FWarehouse { get; set; }

    public string FStatus { get; set; } = null!;

    public string FMode { get; set; } = null!;

    public string FPcinvNo { get; set; } = null!;

    public string FHblNo { get; set; } = null!;

    public string FMblNo { get; set; } = null!;

    public string FPcpoNo { get; set; } = null!;

    public string FBupoNo { get; set; } = null!;

    public DateTime? FEtaIcn { get; set; }

    public DateTime? FEtd { get; set; }

    public string FLoading { get; set; } = null!;

    public DateTime? FEta { get; set; }

    public string FDestination { get; set; } = null!;

    public string FCarrier { get; set; } = null!;

    public string FRouting { get; set; } = null!;

    public string FBranch { get; set; } = null!;

    public DateTime? FEtaWh { get; set; }

    public string FWttype { get; set; } = null!;

    public string FSalestype { get; set; } = null!;

    public DateTime? FDocdate { get; set; }

    public DateTime? FCustomsclear { get; set; }

    public string FEntryno { get; set; } = null!;

    public string FCicurrency { get; set; } = null!;

    public double FCivalue { get; set; }

    public string FCivterms { get; set; } = null!;

    public int FBuyer { get; set; }

    public double FRate { get; set; }

    public string FRemark { get; set; } = null!;

    public string FClosed { get; set; } = null!;

    public string FInactive { get; set; } = null!;

    public string FU1id { get; set; } = null!;

    public DateTime? FU1date { get; set; }

    public string FU2id { get; set; } = null!;

    public DateTime? FU2date { get; set; }

    public string FInvfile { get; set; } = null!;

    public Guid Rowguid { get; set; }
}
