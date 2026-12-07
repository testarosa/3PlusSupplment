using System;
using System.Collections.Generic;

namespace PlusWebApi.Models;

public partial class TUser
{
    public string FUserId { get; set; } = null!;

    public string FPassword { get; set; } = null!;

    public string FUserName { get; set; } = null!;

    public string FEmail { get; set; } = null!;

    public int FGroupId { get; set; }

    public string FLoginFlag { get; set; } = null!;

    public string FBranch { get; set; } = null!;

    public string FPhone { get; set; } = null!;

    public string FFax { get; set; } = null!;

    public Guid Rowguid { get; set; }

    public string FEncSubscriptionId { get; set; } = null!;

    public string FSubscriptionId { get; set; } = null!;

    public string FIsfUserId { get; set; } = null!;

    public string FIsfUserPw { get; set; } = null!;
}
