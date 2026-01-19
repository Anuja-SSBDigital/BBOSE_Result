using System;
using System.Collections.Generic;

namespace BbosePre_WebApp.EntityModels;

public partial class ExamTypeMst
{
    public int PkExamTypeId { get; set; }

    public string? ExamType { get; set; }

    public string? ExamTypeAlias { get; set; }

    public int? IsActive { get; set; }

    public virtual ICollection<StudentMst> StudentMsts { get; set; } = new List<StudentMst>();
}
