using System;
using System.Collections.Generic;

namespace BbosePre_WebApp.EntityModels;

public partial class Newcollege
{
    public int? UserId { get; set; }

    public string? Email { get; set; }

    public string? PasswordHash { get; set; }

    public string? Salt { get; set; }

    public string? PlainTextPassword { get; set; }

    public string? FullName { get; set; }

    public string? CollegeCode { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? LoggedAt { get; set; }

    public string? Ipaddress { get; set; }

    public string? UserAgent { get; set; }

    public string? CollegeName { get; set; }

    public string? FkRoleId { get; set; }
}
