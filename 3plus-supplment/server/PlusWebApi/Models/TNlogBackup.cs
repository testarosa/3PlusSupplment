using System;
using System.Collections.Generic;

namespace PlusWebApi.Models;

public partial class TNlogBackup
{
    public int FIdex { get; set; }

    public string FBackupName { get; set; } = null!;

    public string FDescription { get; set; } = null!;

    public string FBackupType { get; set; } = null!;

    public string FDeviceType { get; set; } = null!;

    public DateTime? FPeriodFrom { get; set; }

    public DateTime? FPeriodTo { get; set; }

    public Guid Rowguid { get; set; }
}
