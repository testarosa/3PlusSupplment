using System;
using System.Collections.Generic;

namespace PlusWebApi.Models;

public partial class TDocattach
{
    public int FId { get; set; }

    public int FDocDtid { get; set; }

    public int FAttachType { get; set; }

    public int FLogFileId { get; set; }

    public Guid Rowguid { get; set; }
}
