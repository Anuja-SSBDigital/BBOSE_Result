using System;
using System.Collections.Generic;

namespace BbosePre_WebApp.EntityModels;

public partial class StuMst
{
    public string? PkStudentId { get; set; }

    public string? RegistrationNumber { get; set; }

    public string? EnrollnmentNo { get; set; }

    public string? StudentFullName { get; set; }

    public string? FatherName { get; set; }

    public string? MotherName { get; set; }

    public DateTime? DateOfBirth { get; set; }

    public string? FkCollegeId { get; set; }

    public string? FkCasteCategoryId { get; set; }

    public string? FkGenderId { get; set; }

    public string? FkExamTypeId { get; set; }

    public string? AdmissionType { get; set; }

    public string? MobileNo { get; set; }

    public string? EmailId { get; set; }

    public string? PhotoPath { get; set; }

    public string? SignaturePath { get; set; }

    public string? Address { get; set; }

    public string? PinCode { get; set; }

    public string? RollNumber { get; set; }

    public string? TheoryCenterCode { get; set; }

    public string? TheoryCenterName { get; set; }

    public string? PracticalCenterCode { get; set; }

    public string? PracticalCenterName { get; set; }

    public string? IsBlocked { get; set; }

    public string? BlockedRemarks { get; set; }

    public string? UpdatedField { get; set; }

    public string? AadharNumber { get; set; }

    public string? StudyCenterCode { get; set; }

    public string? SubjectPaperCode { get; set; }

    public string? SubjectOrder { get; set; }
}
