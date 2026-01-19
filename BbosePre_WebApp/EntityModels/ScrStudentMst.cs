using System;
using System.Collections.Generic;

namespace BbosePre_WebApp.EntityModels;

public partial class ScrStudentMst
{
    public int PkScrutinyId { get; set; }

    public string? ApplicationNumber { get; set; }

    public string? RegistrationNumber { get; set; }

    public string? RollNumber { get; set; }

    public string? StudentFullName { get; set; }

    public string? FatherName { get; set; }

    public string? MotherName { get; set; }

    public string? MobileNo { get; set; }

    public string? EmailId { get; set; }

    public string? PhotoPath { get; set; }

    public string? SignaturePath { get; set; }

    public int? FkExamTypeid { get; set; }

    public int? FkCollegeId { get; set; }

    public int? FkCasteCategoryId { get; set; }

    public int? FkGenderId { get; set; }

    public DateOnly? DateOfBirth { get; set; }

    public bool? IsActive { get; set; }

    public virtual ICollection<ScrSubjectApplied> ScrSubjectApplieds { get; set; } = new List<ScrSubjectApplied>();
}
