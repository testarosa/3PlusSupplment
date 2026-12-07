using System;
using System.Collections.Generic;

namespace PlusWebApi.Models;

public partial class TGencontainer
{
    public int FId { get; set; }

    public int FGenmainid { get; set; }

    public string FContainerNo { get; set; } = null!;

    public string FConType { get; set; } = null!;

    public string FSealNo { get; set; } = null!;

    public int FPkgs { get; set; }

    public Guid Rowguid { get; set; }
}
