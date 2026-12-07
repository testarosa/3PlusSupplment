using System;
using System.Collections.Generic;

namespace PlusWebApi.Models;

public partial class TCodedatum
{
    public int FId { get; set; }

    public string FName { get; set; } = null!;

    public string FSname { get; set; } = null!;

    public string FAddress { get; set; } = null!;

    public string FSaddress { get; set; } = null!;

    public string FPhone { get; set; } = null!;

    public string FFax { get; set; } = null!;

    public string FUrl { get; set; } = null!;

    public string FAreaCode { get; set; } = null!;

    public string FAcmeId { get; set; } = null!;

    public string FIatano { get; set; } = null!;

    public string FIssuePlace { get; set; } = null!;

    public string FEarningGlno { get; set; } = null!;

    public string FArglno { get; set; } = null!;

    public string FApglno { get; set; } = null!;

    public string FAgentGlno { get; set; } = null!;

    public string FInvoremarks { get; set; } = null!;

    public string FCrdrremarks { get; set; } = null!;

    public string FOianremarks { get; set; } = null!;

    public string FAianremarks { get; set; } = null!;

    public string FFmcno { get; set; } = null!;

    public string FInvoiceNo { get; set; } = null!;

    public string FCrDbNo { get; set; } = null!;

    public string FOirefPrefix { get; set; } = null!;

    public string FOirefNo { get; set; } = null!;

    public string FOorefPrefix { get; set; } = null!;

    public string FOorefNo { get; set; } = null!;

    public string FAirefPrefix { get; set; } = null!;

    public string FAirefNo { get; set; } = null!;

    public string FAorefPrefix { get; set; } = null!;

    public string FAorefNo { get; set; } = null!;

    public DateTime? FCloseDate { get; set; }

    public double FNextItno { get; set; }

    public double FEndItno { get; set; }

    public string FMpword { get; set; } = null!;

    public string FSpword { get; set; } = null!;

    public string FAohawbPreFix { get; set; } = null!;

    public string FAohawbNo { get; set; } = null!;

    public string FOohblpreFix { get; set; } = null!;

    public string FOohblno { get; set; } = null!;

    public int FMaxUser { get; set; }

    public string FOtherFlag1 { get; set; } = null!;

    public string FOtherFlag2 { get; set; } = null!;

    public string FOtherFlag3 { get; set; } = null!;

    public string FOtherFlag4 { get; set; } = null!;

    public string FOtherFlag5 { get; set; } = null!;

    public string FHblBodyVsl { get; set; } = null!;

    public string FHblBodyLport { get; set; } = null!;

    public string FHblBodyDesc1 { get; set; } = null!;

    public string FHblBodyDesc2 { get; set; } = null!;

    public string FAgentRevGlno { get; set; } = null!;

    public string FOohOfrtCode { get; set; } = null!;

    public string FIrsno { get; set; } = null!;

    public string FIrstype { get; set; } = null!;

    public string FContact { get; set; } = null!;

    public string FCity { get; set; } = null!;

    public string FState { get; set; } = null!;

    public string FZipCode { get; set; } = null!;

    public string FCountry { get; set; } = null!;

    public string FPartyType { get; set; } = null!;

    public string FOobookPreFix { get; set; } = null!;

    public string FOobookNo { get; set; } = null!;

    public string FOoquotePreFix { get; set; } = null!;

    public string FOoquoteNo { get; set; } = null!;

    public int FAgr1 { get; set; }

    public int FAgr2 { get; set; }

    public int FAgr3 { get; set; }

    public int FHawbpsize { get; set; }

    public string FEmailSignature { get; set; } = null!;

    public string FEmailSmtpserver { get; set; } = null!;

    public string FEmail { get; set; } = null!;

    public string FFileServer { get; set; } = null!;

    public string FFaxServer { get; set; } = null!;

    public string FOohblform { get; set; } = null!;

    public string FOihchg { get; set; } = null!;

    public string FAihchg { get; set; } = null!;

    public string FCurrency { get; set; } = null!;

    public string FInternational { get; set; } = null!;

    public string FWhrcptPreFix { get; set; } = null!;

    public string FWhrcptNo { get; set; } = null!;

    public string FTloadPreFix { get; set; } = null!;

    public string FTloadNo { get; set; } = null!;

    public string FUseFcr { get; set; } = null!;

    public string FAomchg { get; set; } = null!;

    public string FAohchg { get; set; } = null!;

    public double FEurrate { get; set; }

    public double FOianfontSize { get; set; }

    public double FAianfontSize { get; set; }

    public string FPaperSize { get; set; } = null!;

    public double FInvoiceFontSize { get; set; }

    public double FCrdrfontSize { get; set; }

    public double FLocalStmtFontSize { get; set; }

    public double FAgentStmtFontSize { get; set; }

    public string FLocalStmtRemarks { get; set; } = null!;

    public string FAgentStmtRemarks { get; set; } = null!;

    public string FCheckForm { get; set; } = null!;

    public string FInvoicePrefix { get; set; } = null!;

    public string FCrDbPrefix { get; set; } = null!;

    public string FPodoremarks { get; set; } = null!;

    public double FPodofontSize { get; set; }

    public string FOihfrtChg { get; set; } = null!;

    public string FMultipleName { get; set; } = null!;

    public int FComid1 { get; set; }

    public int FComid2 { get; set; }

    public int FComid3 { get; set; }

    public int FComid4 { get; set; }

    public int FComid5 { get; set; }

    public string FOohblcopyForm { get; set; } = null!;

    public string FHeadtype { get; set; } = null!;

    public string FNotifyLoc { get; set; } = null!;

    public string FUseBranch { get; set; } = null!;

    public string FLabelForm { get; set; } = null!;

    public string FOimfrtChg { get; set; } = null!;

    public string FFcountry { get; set; } = null!;

    public string FOohbookremark { get; set; } = null!;

    public DateTime? FCheckPrintDate { get; set; }

    public string FLocalAddress { get; set; } = null!;

    public string FBlremarks { get; set; } = null!;

    public Guid Rowguid { get; set; }
}
