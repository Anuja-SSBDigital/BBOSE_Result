using System;
using System.Collections.Generic;

namespace BbosePre_WebApp.EntityModels;

public partial class ExpulsionDetail
{
    public string Rollcode { get; set; } = null!;

    public string RollNumber { get; set; } = null!;

    public string? Filename { get; set; }

    public DateTime? InsertedDate { get; set; }
}
