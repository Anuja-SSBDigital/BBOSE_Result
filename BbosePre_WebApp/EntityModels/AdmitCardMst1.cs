using System;
using System.Collections.Generic;

namespace BbosePre_WebApp.EntityModels;

public partial class AdmitCardMst1
{
    public string? AdmissionType { get; set; }

    public string? ExamType { get; set; }

    public string? RegistrationNumber { get; set; }

    public string? RollNumber { get; set; }

    public string? SubjectPaperCode { get; set; }

    public int? IsPracticalPaper { get; set; }
}
