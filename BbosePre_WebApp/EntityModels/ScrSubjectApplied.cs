using System;
using System.Collections.Generic;

namespace BbosePre_WebApp.EntityModels;

public partial class ScrSubjectApplied
{
    public int PkSubjectAppIieId { get; set; }

    public int? FkScrutinyId { get; set; }

    public int? FkSubjectPaperId { get; set; }

    public bool? IsScrutinyApplied { get; set; }

    public bool? IsActive { get; set; }

    public virtual ScrStudentMst? FkScrutiny { get; set; }

    public virtual SubjectPaperMst? FkSubjectPaper { get; set; }
}
