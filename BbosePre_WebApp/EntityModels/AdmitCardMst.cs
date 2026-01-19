using System;
using System.Collections.Generic;

namespace BbosePre_WebApp.EntityModels;

public partial class AdmitCardMst
{
    public string? ExamType { get; set; }

    public string? AdmissionType { get; set; }

    public string? Rollcode { get; set; }

    public string? RollNumber { get; set; }

    public string? SubjectPaperCode { get; set; }

    public bool? IspracticalPaper { get; set; }

    public string? RegistrationNo { get; set; }
}
