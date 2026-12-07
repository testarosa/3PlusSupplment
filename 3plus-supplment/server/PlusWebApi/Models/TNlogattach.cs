using System;
using System.Collections.Generic;

namespace PlusWebApi.Models;

public partial class TNlogattach
{
    public int FIdex { get; set; }

    public int FLogHdid { get; set; }

    public int FLogFileId { get; set; }

    public Guid Rowguid { get; set; }
}
