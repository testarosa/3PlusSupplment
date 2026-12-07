using System;
using System.Collections.Generic;

namespace PlusWebApi.Models;

public partial class TInitclient
{
    public int FId { get; set; }

    public string FMacId { get; set; } = null!;

    public string FServerName { get; set; } = null!;

    public string FFileServer { get; set; } = null!;

    public string FFaxServer { get; set; } = null!;

    public string FPrintAwbM { get; set; } = null!;

    public string FPrintFontAwbM { get; set; } = null!;

    public string FPrintAwbH { get; set; } = null!;

    public string FPrintFontAwbH { get; set; } = null!;

    public string FPrintOceanBl { get; set; } = null!;

    public string FPrintFontOceanBl { get; set; } = null!;

    public string FPrintCheck { get; set; } = null!;

    public string FPrintFontCheck { get; set; } = null!;

    public string FPrintIt { get; set; } = null!;

    public string FPrintFontIt { get; set; } = null!;

    public string FPrintDo { get; set; } = null!;

    public string FPrintFontDo { get; set; } = null!;

    public string FPrintLabel { get; set; } = null!;

    public string FPrintFontLabel { get; set; } = null!;

    public string FPrintFolderLabel { get; set; } = null!;

    public string FPrintFontFolderLabel { get; set; } = null!;

    public string FPrintBankDraft { get; set; } = null!;

    public string FPrintFontBankDraft { get; set; } = null!;

    public string FPrintAirLabel { get; set; } = null!;

    public string FPrintFontAirLabel { get; set; } = null!;

    public string FPrintHawaiiBl { get; set; } = null!;

    public string FPrintFontHawaiiBl { get; set; } = null!;

    public string FPrintExtra1 { get; set; } = null!;

    public string FPrintFontExtra1 { get; set; } = null!;

    public string FPrintExtra2 { get; set; } = null!;

    public string FPrintFontExtra2 { get; set; } = null!;

    public string FPrintExtra3 { get; set; } = null!;

    public string FPrintFontExtra3 { get; set; } = null!;

    public string FPrintExtra4 { get; set; } = null!;

    public string FPrintFontExtra4 { get; set; } = null!;

    public string FPrintExtra5 { get; set; } = null!;

    public string FPrintFontExtra5 { get; set; } = null!;

    public Guid Rowguid { get; set; }
}
