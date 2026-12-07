using System;
using System.Collections.Generic;

namespace PlusWebApi.Models;

public partial class TNlogfile
{
    public int FIdex { get; set; }

    public string FFileName { get; set; } = null!;

    public int FFileSize { get; set; }

    public string FOfileName { get; set; } = null!;

    public int FFileType { get; set; }

    public Guid Rowguid { get; set; }
}
