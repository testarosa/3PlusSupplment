using System;
using System.Collections.Generic;

namespace PlusWebApi.Models;

public partial class TNlogmain
{
    public int FIdex { get; set; }

    public string FType { get; set; } = null!;

    public string FSenderId { get; set; } = null!;

    public string FSenderInfo { get; set; } = null!;

    public string FTitle { get; set; } = null!;

    public string FBody { get; set; } = null!;

    public int FLogFileId { get; set; }

    public DateTime? FPostDate { get; set; }

    public string FSid { get; set; } = null!;

    public int FShdid { get; set; }

    public string FTbname { get; set; } = null!;

    public int FTbid { get; set; }

    public string FWait { get; set; } = null!;

    public string FBackup { get; set; } = null!;

    public int FBackupId { get; set; }

    public Guid Rowguid { get; set; }
}
