using System;
using System.Collections.Generic;

namespace BbosePre_WebApp.EntityModels;

public partial class BboseOlddatum
{
    public string? RegNo { get; set; }

    public string? StudentName { get; set; }

    public string? FatherName { get; set; }

    public string? MotherName { get; set; }

    public string? ExamType { get; set; }

    public string? RegType { get; set; }

    public string? Subjectname { get; set; }

    public string? SubjectCode { get; set; }

    public string? TheroyMarks { get; set; }

    public string? PracticalMarks { get; set; }

    public string? SubjectTotal { get; set; }

    public string? SubjectRemarks { get; set; }

    public bool? IsnewApplied { get; set; }

    public bool? Isactive { get; set; }
}
