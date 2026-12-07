using System;
using System.Collections.Generic;

namespace PlusWebApi.Models;

public partial class TCodebranch
{
    public int FId { get; set; }

    public string FBranch { get; set; } = null!;

    public string FName { get; set; } = null!;

    public string FAddress { get; set; } = null!;

    public string FPhone { get; set; } = null!;

    public string FFax { get; set; } = null!;

    public string FAreaCode { get; set; } = null!;

    public string FIssuePlace { get; set; } = null!;

    public string FInvoicePrefix { get; set; } = null!;

    public string FInvoiceNo { get; set; } = null!;

    public string FCrDbPrefix { get; set; } = null!;

    public string FCrDbNo { get; set; } = null!;

    public string FOirefPrefix { get; set; } = null!;

    public string FOirefNo { get; set; } = null!;

    public string FOorefPrefix { get; set; } = null!;

    public string FOorefNo { get; set; } = null!;

    public string FAirefPrefix { get; set; } = null!;

    public string FAirefNo { get; set; } = null!;

    public string FAorefPrefix { get; set; } = null!;

    public string FAorefNo { get; set; } = null!;

    public string FAohawbPreFix { get; set; } = null!;

    public string FAohawbNo { get; set; } = null!;

    public string FOohblpreFix { get; set; } = null!;

    public string FOohblno { get; set; } = null!;

    public string FOobookPreFix { get; set; } = null!;

    public string FOobookNo { get; set; } = null!;

    public string FOoquotePreFix { get; set; } = null!;

    public string FOoquoteNo { get; set; } = null!;

    public string FWhrcptPreFix { get; set; } = null!;

    public string FWhrcptNo { get; set; } = null!;

    public string FTloadPreFix { get; set; } = null!;

    public string FTloadNo { get; set; } = null!;

    public string FIatano { get; set; } = null!;

    public string FLocalAddress { get; set; } = null!;

    public Guid Rowguid { get; set; }

    public string FInvoRemarks { get; set; } = null!;

    public string FCrDrRemarks { get; set; } = null!;

    public string FLocalStmtRemarks { get; set; } = null!;

    public string FAgentStmtRemarks { get; set; } = null!;
}
