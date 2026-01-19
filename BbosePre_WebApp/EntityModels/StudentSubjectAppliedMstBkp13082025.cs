using System;
using System.Collections.Generic;

namespace BbosePre_WebApp.EntityModels;

public partial class StudentSubjectAppliedMstBkp13082025
{
    public int PkSubjectAppliedId { get; set; }

    public int? FkStudentId { get; set; }

    public int? FkSubjectPaperId { get; set; }

    public int? SubjectOrder { get; set; }
}
