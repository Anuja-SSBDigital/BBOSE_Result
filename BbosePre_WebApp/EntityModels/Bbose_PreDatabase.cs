using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace BbosePre_WebApp.EntityModels;

public partial class Bbose_PreDatabase : DbContext
{
    public Bbose_PreDatabase()
    {
    }

    public Bbose_PreDatabase(DbContextOptions<Bbose_PreDatabase> options)
        : base(options)
    {
    }

    public virtual DbSet<AdmitCardMst> AdmitCardMsts { get; set; }

    public virtual DbSet<AdmitCardMst1> AdmitCardMsts1 { get; set; }

    public virtual DbSet<AttendencePractical11102025DataconInterBboseBbosePracticalAttendance20250922185910> AttendencePractical11102025DataconInterBboseBbosePracticalAttendance20250922185910s { get; set; }

    public virtual DbSet<AttendenceTheory11102025DataconInterBboseBboseTheoryAttendance20250922185947> AttendenceTheory11102025DataconInterBboseBboseTheoryAttendance20250922185947s { get; set; }

    public virtual DbSet<BacklogDataBbose> BacklogDataBboses { get; set; }

    public virtual DbSet<BboseCollegeLogin> BboseCollegeLogins { get; set; }

    public virtual DbSet<BboseOld12thDatum> BboseOld12thData { get; set; }

    public virtual DbSet<BboseOldNewRemaining> BboseOldNewRemainings { get; set; }

    public virtual DbSet<BboseOlddatum> BboseOlddata { get; set; }

    public virtual DbSet<BboseSubjectSchema> BboseSubjectSchemas { get; set; }

    public virtual DbSet<Bbosedec2024Exam> Bbosedec2024Exams { get; set; }

    public virtual DbSet<Bbosedec2024Practicalcentre> Bbosedec2024Practicalcentres { get; set; }

    public virtual DbSet<Bbosedec2024fordatabaseTheory> Bbosedec2024fordatabaseTheories { get; set; }

    public virtual DbSet<BbosemasterDec2024> BbosemasterDec2024s { get; set; }

    public virtual DbSet<CasteCategoryMst> CasteCategoryMsts { get; set; }

    public virtual DbSet<CollMst> CollMsts { get; set; }

    public virtual DbSet<CollegeMst> CollegeMsts { get; set; }

    public virtual DbSet<DistrictOrderMst> DistrictOrderMsts { get; set; }

    public virtual DbSet<ExamTypeMst> ExamTypeMsts { get; set; }

    public virtual DbSet<ExpulsionBboseexpulsion202418092025> ExpulsionBboseexpulsion202418092025s { get; set; }

    public virtual DbSet<ExpulsionDetail> ExpulsionDetails { get; set; }

    public virtual DbSet<Fly11102025DataconInterBboseBboseTheoryFly20251011115422> Fly11102025DataconInterBboseBboseTheoryFly20251011115422s { get; set; }

    public virtual DbSet<FlyDetail> FlyDetails { get; set; }

    public virtual DbSet<FlyInput> FlyInputs { get; set; }

    public virtual DbSet<FlyReceived> FlyReceiveds { get; set; }

    public virtual DbSet<FlyWantingMailSysaBboseInterFlyWanting16102025> FlyWantingMailSysaBboseInterFlyWanting16102025s { get; set; }

    public virtual DbSet<GenderMst> GenderMsts { get; set; }

    public virtual DbSet<InactivePageMst> InactivePageMsts { get; set; }

    public virtual DbSet<InputMark> InputMarks { get; set; }

    public virtual DbSet<Lessthanfivesubject> Lessthanfivesubjects { get; set; }

    public virtual DbSet<LinkMst> LinkMsts { get; set; }

    public virtual DbSet<MailForLitho24Page> MailForLitho24Pages { get; set; }

    public virtual DbSet<MarksProcessed> MarksProcesseds { get; set; }

    public virtual DbSet<MarksProcessedBkp22102025> MarksProcessedBkp22102025s { get; set; }

    public virtual DbSet<MarksProcessedBkp29102025> MarksProcessedBkp29102025s { get; set; }

    public virtual DbSet<MasterDataBbose6072025Class12thnew> MasterDataBbose6072025Class12thnews { get; set; }

    public virtual DbSet<MismatchRound2Collatior0212th> MismatchRound2Collatior0212ths { get; set; }

    public virtual DbSet<MismatchRound312thCollationMismatchRound03> MismatchRound312thCollationMismatchRound03s { get; set; }

    public virtual DbSet<Newcollege> Newcolleges { get; set; }

    public virtual DbSet<NotificationMst> NotificationMsts { get; set; }

    public virtual DbSet<ObjectiveMarksInput> ObjectiveMarksInputs { get; set; }

    public virtual DbSet<ObjectiveMarksReceived> ObjectiveMarksReceiveds { get; set; }

    public virtual DbSet<Omr11102025BboseInterOmrFinalData33554> Omr11102025BboseInterOmrFinalData33554s { get; set; }

    public virtual DbSet<Omr11102025MaplesDatum> Omr11102025MaplesData { get; set; }

    public virtual DbSet<OmrDetail> OmrDetails { get; set; }

    public virtual DbSet<OmrWantingMailSysaBboseInterOmrWantingAttendanceStatus16102025> OmrWantingMailSysaBboseInterOmrWantingAttendanceStatus16102025s { get; set; }

    public virtual DbSet<PhotoName> PhotoNames { get; set; }

    public virtual DbSet<Practical11102025DataconInterBboseBbosePracticalFoil20251011115813> Practical11102025DataconInterBboseBbosePracticalFoil20251011115813s { get; set; }

    public virtual DbSet<PracticalAttendence> PracticalAttendences { get; set; }

    public virtual DbSet<PracticalAttendenceInput> PracticalAttendenceInputs { get; set; }

    public virtual DbSet<PracticalAttendenceReceived> PracticalAttendenceReceiveds { get; set; }

    public virtual DbSet<PracticalAwardInterPracticalAwardFinalData18652> PracticalAwardInterPracticalAwardFinalData18652s { get; set; }

    public virtual DbSet<PracticalAwardMarksReceived> PracticalAwardMarksReceiveds { get; set; }

    public virtual DbSet<PracticalCenterDistrict> PracticalCenterDistricts { get; set; }

    public virtual DbSet<PracticalDetail> PracticalDetails { get; set; }

    public virtual DbSet<PracticalFinalInterPracticalAwardFinalData18696> PracticalFinalInterPracticalAwardFinalData18696s { get; set; }

    public virtual DbSet<PracticalFoilMarksReceived> PracticalFoilMarksReceiveds { get; set; }

    public virtual DbSet<PracticalMarksInput> PracticalMarksInputs { get; set; }

    public virtual DbSet<PracticalTheoryBboseDec2024routine> PracticalTheoryBboseDec2024routines { get; set; }

    public virtual DbSet<PracticalWantingMailSysaBboseInterPracticalWanting16092025> PracticalWantingMailSysaBboseInterPracticalWanting16092025s { get; set; }

    public virtual DbSet<PublishedResult> PublishedResults { get; set; }

    public virtual DbSet<Round112thResultMismatch> Round112thResultMismatches { get; set; }

    public virtual DbSet<ScrNotificationMst> ScrNotificationMsts { get; set; }

    public virtual DbSet<ScrStudentMst> ScrStudentMsts { get; set; }

    public virtual DbSet<ScrSubjectApplied> ScrSubjectApplieds { get; set; }

    public virtual DbSet<SignName> SignNames { get; set; }

    public virtual DbSet<StuMst> StuMsts { get; set; }

    public virtual DbSet<StudentMst> StudentMsts { get; set; }

    public virtual DbSet<StudentMstBkp04082025> StudentMstBkp04082025s { get; set; }

    public virtual DbSet<StudentMstBkp09082025BeforeGoinglive> StudentMstBkp09082025BeforeGoinglives { get; set; }

    public virtual DbSet<StudentSubjectAppliedMst> StudentSubjectAppliedMsts { get; set; }

    public virtual DbSet<StudentSubjectAppliedMstBkp13082025> StudentSubjectAppliedMstBkp13082025s { get; set; }

    public virtual DbSet<SubjectPaperMst> SubjectPaperMsts { get; set; }

    public virtual DbSet<SubjectiveAwardMarksReceived> SubjectiveAwardMarksReceiveds { get; set; }

    public virtual DbSet<SubjectiveFoilMarksReceived> SubjectiveFoilMarksReceiveds { get; set; }

    public virtual DbSet<SubjectiveMarksInput> SubjectiveMarksInputs { get; set; }

    public virtual DbSet<SubjectiveonlineMarksReceived> SubjectiveonlineMarksReceiveds { get; set; }

    public virtual DbSet<Subjectmst> Subjectmsts { get; set; }

    public virtual DbSet<TheoryAttendence> TheoryAttendences { get; set; }

    public virtual DbSet<TheoryBboseDec2024routine> TheoryBboseDec2024routines { get; set; }

    public virtual DbSet<Theorycenter> Theorycenters { get; set; }

    public virtual DbSet<TheroyAttendenceInput> TheroyAttendenceInputs { get; set; }

    public virtual DbSet<TheroyAttendenceReceived> TheroyAttendenceReceiveds { get; set; }

    public virtual DbSet<TheroyAwardInterBboseTheoryAwardFinalData33552> TheroyAwardInterBboseTheoryAwardFinalData33552s { get; set; }

    public virtual DbSet<TheroyFinal15102025BboseInterTheoryConsolidatedAwardFoilOnlineFinaldatum> TheroyFinal15102025BboseInterTheoryConsolidatedAwardFoilOnlineFinaldata { get; set; }

    public virtual DbSet<TheroyFoilInterBboseTheoryFoilFinalData318637108> TheroyFoilInterBboseTheoryFoilFinalData318637108s { get; set; }

    public virtual DbSet<UseMst> UseMsts { get; set; }

    public virtual DbSet<UserMst> UserMsts { get; set; }

    public virtual DbSet<UserRoleMst> UserRoleMsts { get; set; }

    public virtual DbSet<ZEromarksinawardpractical> ZEromarksinawardpracticals { get; set; }

  

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.UseCollation("Latin1_General_CI_AI");

        modelBuilder.Entity<AdmitCardMst>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Admit_Card_Mst");

            entity.Property(e => e.AdmissionType)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ExamType)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.RegistrationNo)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.RollNumber)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Rollcode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.SubjectPaperCode)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<AdmitCardMst1>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("AdmitCard_Mst");

            entity.Property(e => e.AdmissionType)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ExamType)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.RegistrationNumber)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.RollNumber)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.SubjectPaperCode)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<AttendencePractical11102025DataconInterBboseBbosePracticalAttendance20250922185910>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Attendence_Practical_11102025_Datacon_Inter_BBOSE_BBOSE_PRACTICAL_ATTENDANCE_20250922185910");

            entity.Property(e => e.FinalAbs)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("FINAL_ABS");
            entity.Property(e => e.Newrol)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("NEWROL");
            entity.Property(e => e.Schcd)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("SCHCD");
            entity.Property(e => e.Subcode)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("SUBCODE");
        });

        modelBuilder.Entity<AttendenceTheory11102025DataconInterBboseBboseTheoryAttendance20250922185947>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("attendence_theory_11102025_Datacon_Inter_BBOSE_BBOSE_THEORY_ATTENDANCE_20250922185947");

            entity.Property(e => e.FinalAbs)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("FINAL_ABS");
            entity.Property(e => e.Newrol)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("NEWROL");
            entity.Property(e => e.Schcd)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("SCHCD");
            entity.Property(e => e.Subcode)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("SUBCODE");
        });

        modelBuilder.Entity<BacklogDataBbose>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("backlog_data_bbose");

            entity.Property(e => e.CandidateId)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Candidate_ID");
            entity.Property(e => e.CorrectBoard)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Correct_Board");
            entity.Property(e => e.Dob)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("DOB");
            entity.Property(e => e.EnrollmentNo)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Enrollment_No");
            entity.Property(e => e.ExamCenter)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Exam_Center");
            entity.Property(e => e.ExamCenterCode)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Exam_Center_Code");
            entity.Property(e => e.ExamRoll)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Exam_Roll");
            entity.Property(e => e.ExamType)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Exam_Type");
            entity.Property(e => e.FatherName)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Father_Name");
            entity.Property(e => e.GrandTotal)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Grand_Total");
            entity.Property(e => e.IsCountedInTotal)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Is_Counted_In_Total");
            entity.Property(e => e.IsOldMarks)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Is_Old_Marks");
            entity.Property(e => e.IsScrutinyUpdated)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Is_Scrutiny_Updated");
            entity.Property(e => e.IsToc)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Is_TOC");
            entity.Property(e => e.MotherName)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Mother_Name");
            entity.Property(e => e.NoOfAttempt)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("No_of_Attempt");
            entity.Property(e => e.NoOfAttempts)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("No_Of_Attempts");
            entity.Property(e => e.PreviousExam)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Previous_Exam");
            entity.Property(e => e.RegNo)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Reg_No");
            entity.Property(e => e.RegType)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Reg_Type");
            entity.Property(e => e.ResultPassFail)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Result_Pass_Fail");
            entity.Property(e => e.StudentName)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Student_Name");
            entity.Property(e => e.StudyCentreCode)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Study_Centre_Code");
            entity.Property(e => e.StudyCentreDistrict)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Study_Centre_District");
            entity.Property(e => e.StudyCentreName)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Study_Centre_Name");
            entity.Property(e => e.Subject1AbsentPractical)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Subject_1_Absent_Practical");
            entity.Property(e => e.Subject1AbsentTheory)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Subject_1_Absent_Theory");
            entity.Property(e => e.Subject1Code)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Subject_1_Code");
            entity.Property(e => e.Subject1IsPractical)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Subject_1_Is_Practical");
            entity.Property(e => e.Subject1Name)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Subject_1_Name");
            entity.Property(e => e.Subject1PracticalMarks)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Subject_1_Practical_Marks");
            entity.Property(e => e.Subject1Remarks)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Subject_1_Remarks");
            entity.Property(e => e.Subject1TheoryMarks)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Subject_1_Theory_Marks");
            entity.Property(e => e.Subject1TotalMarks)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Subject_1_Total_Marks");
            entity.Property(e => e.Subject2AbsentPractical)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Subject_2_Absent_Practical");
            entity.Property(e => e.Subject2AbsentTheory)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Subject_2_Absent_Theory");
            entity.Property(e => e.Subject2Code)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Subject_2_Code");
            entity.Property(e => e.Subject2IsPractical)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Subject_2_Is_Practical");
            entity.Property(e => e.Subject2Name)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Subject_2_Name");
            entity.Property(e => e.Subject2PracticalMarks)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Subject_2_Practical_Marks");
            entity.Property(e => e.Subject2Remarks)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Subject_2_Remarks");
            entity.Property(e => e.Subject2TheoryMarks)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Subject_2_Theory_Marks");
            entity.Property(e => e.Subject2TotalMarks)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Subject_2_Total_Marks");
            entity.Property(e => e.Subject3AbsentPractical)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Subject_3_Absent_Practical");
            entity.Property(e => e.Subject3AbsentTheory)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Subject_3_Absent_Theory");
            entity.Property(e => e.Subject3Code)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Subject_3_Code");
            entity.Property(e => e.Subject3IsPractical)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Subject_3_Is_Practical");
            entity.Property(e => e.Subject3Name)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Subject_3_Name");
            entity.Property(e => e.Subject3PracticalMarks)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Subject_3_Practical_Marks");
            entity.Property(e => e.Subject3Remarks)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Subject_3_Remarks");
            entity.Property(e => e.Subject3TheoryMarks)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Subject_3_Theory_Marks");
            entity.Property(e => e.Subject3TotalMarks)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Subject_3_Total_Marks");
            entity.Property(e => e.Subject4AbsentPractical)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Subject_4_Absent_Practical");
            entity.Property(e => e.Subject4AbsentTheory)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Subject_4_Absent_Theory");
            entity.Property(e => e.Subject4Code)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Subject_4_Code");
            entity.Property(e => e.Subject4IsPractical)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Subject_4_Is_Practical");
            entity.Property(e => e.Subject4Name)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Subject_4_Name");
            entity.Property(e => e.Subject4PracticalMarks)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Subject_4_Practical_Marks");
            entity.Property(e => e.Subject4Remarks)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Subject_4_Remarks");
            entity.Property(e => e.Subject4TheoryMarks)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Subject_4_Theory_Marks");
            entity.Property(e => e.Subject4TotalMarks)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Subject_4_Total_Marks");
            entity.Property(e => e.Subject5AbsentPractical)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Subject_5_Absent_Practical");
            entity.Property(e => e.Subject5AbsentTheory)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Subject_5_Absent_Theory");
            entity.Property(e => e.Subject5Code)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Subject_5_Code");
            entity.Property(e => e.Subject5IsPractical)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Subject_5_Is_Practical");
            entity.Property(e => e.Subject5Name)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Subject_5_Name");
            entity.Property(e => e.Subject5PracticalMarks)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Subject_5_Practical_Marks");
            entity.Property(e => e.Subject5Remarks)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Subject_5_Remarks");
            entity.Property(e => e.Subject5TheoryMarks)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Subject_5_Theory_Marks");
            entity.Property(e => e.Subject5TotalMarks)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Subject_5_Total_Marks");
            entity.Property(e => e.Subject6AbsentPractical)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Subject_6_Absent_Practical");
            entity.Property(e => e.Subject6AbsentTheory)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Subject_6_Absent_Theory");
            entity.Property(e => e.Subject6Code)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Subject_6_Code");
            entity.Property(e => e.Subject6IsPractical)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Subject_6_Is_Practical");
            entity.Property(e => e.Subject6Name)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Subject_6_Name");
            entity.Property(e => e.Subject6PracticalMarks)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Subject_6_Practical_Marks");
            entity.Property(e => e.Subject6Remarks)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Subject_6_Remarks");
            entity.Property(e => e.Subject6TheoryMarks)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Subject_6_Theory_Marks");
            entity.Property(e => e.Subject6TotalMarks)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Subject_6_Total_Marks");
            entity.Property(e => e.Subject7AbsentPractical)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Subject_7_Absent_Practical");
            entity.Property(e => e.Subject7AbsentTheory)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Subject_7_Absent_Theory");
            entity.Property(e => e.Subject7Code)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Subject_7_Code");
            entity.Property(e => e.Subject7IsPractical)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Subject_7_Is_Practical");
            entity.Property(e => e.Subject7Name)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Subject_7_Name");
            entity.Property(e => e.Subject7PracticalMarks)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Subject_7_Practical_Marks");
            entity.Property(e => e.Subject7Remarks)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Subject_7_Remarks");
            entity.Property(e => e.Subject7TheoryMarks)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Subject_7_Theory_Marks");
            entity.Property(e => e.Subject7TotalMarks)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Subject_7_Total_Marks");
            entity.Property(e => e.SubjectRemarks)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Subject_Remarks");
            entity.Property(e => e.TocExamBoard)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("TOC_Exam_Board");
            entity.Property(e => e.TocExamYear)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("TOC_Exam_Year");
            entity.Property(e => e.TocSubject1Code)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("TOC_Subject_1_Code");
            entity.Property(e => e.TocSubject1English)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("TOC_Subject_1_English");
            entity.Property(e => e.TocSubject1Name)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("TOC_Subject_1_Name");
            entity.Property(e => e.TocSubject1ObtainedMarks)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("TOC_Subject_1_Obtained_Marks");
            entity.Property(e => e.TocSubject1PracticalMarks)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("TOC_Subject_1_Practical_Marks");
            entity.Property(e => e.TocSubject1TotalMarks)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("TOC_Subject_1_Total_Marks");
            entity.Property(e => e.TocSubject2Code)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("TOC_Subject_2_Code");
            entity.Property(e => e.TocSubject2English)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("TOC_Subject_2_English");
            entity.Property(e => e.TocSubject2Name)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("TOC_Subject_2_Name");
            entity.Property(e => e.TocSubject2ObtainedMarks)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("TOC_Subject_2_Obtained_Marks");
            entity.Property(e => e.TocSubject2PracticalMarks)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("TOC_Subject_2_Practical_Marks");
            entity.Property(e => e.TocSubject2TotalMarks)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("TOC_Subject_2_Total_Marks");
        });

        modelBuilder.Entity<BboseCollegeLogin>(entity =>
        {
            entity.HasNoKey();

            entity.Property(e => e.Password)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.StudyCentreDistrict)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.StudyCentreName)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.UserName)
                .HasMaxLength(250)
                .IsUnicode(false);
        });

        modelBuilder.Entity<BboseOld12thDatum>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("bbose_old_12thDATA");

            entity.Property(e => e.PracticalMarks1)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("practical_marks1");
            entity.Property(e => e.PracticalMarks2)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("practical_marks2");
            entity.Property(e => e.RegistrationNo)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("Registration_No");
            entity.Property(e => e.Subject1ObtainedMarks)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("subject1_obtained_marks");
            entity.Property(e => e.Subject1total)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("subject1total");
            entity.Property(e => e.Subject2ObtainedMarks)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("subject2_obtained_marks");
            entity.Property(e => e.Subject2total)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("subject2total");
            entity.Property(e => e.TheoryMarks1)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("theory_marks1");
            entity.Property(e => e.TheoryMarks2)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("theory_marks2");
            entity.Property(e => e.Tocsubject1)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("tocsubject1");
            entity.Property(e => e.Tocsubject2)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("tocsubject2");
        });

        modelBuilder.Entity<BboseOldNewRemaining>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("bbose_old_new_remaining");

            entity.Property(e => e.AdmissionType)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.AppliedSubjectCount)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("appliedSubjectCount");
            entity.Property(e => e.AppliedSubjects)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.Enrollment)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("enrollment");
            entity.Property(e => e.ExamType)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.FinalResult)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Final_Result");
            entity.Property(e => e.FinalScore)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Final_Score");
            entity.Property(e => e.FinalScore2)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Final_Score2");
            entity.Property(e => e.Practical1)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.Practical12)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Practical1_2");
            entity.Property(e => e.Practical2)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.Practical21)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Practical2_1");
            entity.Property(e => e.Practical3)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.Practical32)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Practical3_2");
            entity.Property(e => e.Practical4)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.Practical42)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Practical4_2");
            entity.Property(e => e.Practical5)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.Practical52)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Practical5_2");
            entity.Property(e => e.Practical6)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.RegistrationNo)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Registration_No");
            entity.Property(e => e.RegistrationNumber)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.Remarks)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.Result)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.Result1)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.Result12)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Result1_2");
            entity.Property(e => e.Result2)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.Result22)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Result2_2");
            entity.Property(e => e.Result3)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.Result32)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Result3_2");
            entity.Property(e => e.Result4)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.Result42)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Result4_2");
            entity.Property(e => e.Result5)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.Result52)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Result5_2");
            entity.Property(e => e.Result6)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.RollNumber)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Roll_number");
            entity.Property(e => e.Session)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.Subject1)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.Subject12)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Subject1_2");
            entity.Property(e => e.Subject1Code)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Subject1_Code");
            entity.Property(e => e.Subject1Code2)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Subject1_Code2");
            entity.Property(e => e.Subject2)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.Subject22)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Subject2_2");
            entity.Property(e => e.Subject2Code)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Subject2_Code");
            entity.Property(e => e.Subject2Code2)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Subject2_Code2");
            entity.Property(e => e.Subject3)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.Subject32)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Subject3_2");
            entity.Property(e => e.Subject3Code)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Subject3_Code");
            entity.Property(e => e.Subject3Code2)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Subject3_Code2");
            entity.Property(e => e.Subject4)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.Subject42)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Subject4_2");
            entity.Property(e => e.Subject4Code)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Subject4_Code");
            entity.Property(e => e.Subject4Code2)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Subject4_Code2");
            entity.Property(e => e.Subject5)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.Subject52)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Subject5_2");
            entity.Property(e => e.Subject5Code)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Subject5_Code");
            entity.Property(e => e.Subject5Code2)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Subject5_Code2");
            entity.Property(e => e.Subject6)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.Subject6Code)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Subject6_Code");
            entity.Property(e => e.Theory1)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.Theory12)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Theory1_2");
            entity.Property(e => e.Theory2)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.Theory22)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Theory2_2");
            entity.Property(e => e.Theory3)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.Theory32)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Theory3_2");
            entity.Property(e => e.Theory4)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.Theory42)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Theory4_2");
            entity.Property(e => e.Theory5)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.Theory52)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Theory5_2");
            entity.Property(e => e.Theory6)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.Total1)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.Total12)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Total1_2");
            entity.Property(e => e.Total2)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.Total22)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Total2_2");
            entity.Property(e => e.Total3)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.Total32)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Total3_2");
            entity.Property(e => e.Total4)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.Total42)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Total4_2");
            entity.Property(e => e.Total5)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.Total52)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Total5_2");
            entity.Property(e => e.Total6)
                .HasMaxLength(250)
                .IsUnicode(false);
        });

        modelBuilder.Entity<BboseOlddatum>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("bbose_olddata");

            entity.Property(e => e.ExamType)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Exam_Type");
            entity.Property(e => e.FatherName)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Father_Name");
            entity.Property(e => e.Isactive).HasColumnName("isactive");
            entity.Property(e => e.IsnewApplied).HasColumnName("isnewApplied");
            entity.Property(e => e.MotherName)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Mother_Name");
            entity.Property(e => e.PracticalMarks)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.RegNo)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Reg_No");
            entity.Property(e => e.RegType)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Reg_Type");
            entity.Property(e => e.StudentName)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Student_Name");
            entity.Property(e => e.SubjectCode)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.SubjectRemarks)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.SubjectTotal)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("subjectTotal");
            entity.Property(e => e.Subjectname)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.TheroyMarks)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("theroyMarks");
        });

        modelBuilder.Entity<BboseSubjectSchema>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Bbose_Subject_Schema");

            entity.Property(e => e.FullMarks)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("Full_marks");
            entity.Property(e => e.PracticalFullMarks)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("Practical_Full_Marks");
            entity.Property(e => e.SlNo)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("SL_NO");
            entity.Property(e => e.SubCode)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.SubName)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.SubType)
                .HasMaxLength(150)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Bbosedec2024Exam>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("BBOSEDEC2024 EXAM");

            entity.Property(e => e.Address)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("address");
            entity.Property(e => e.Address2)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("address2");
            entity.Property(e => e.Applicantname)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("applicantname");
            entity.Property(e => e.Category)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("category");
            entity.Property(e => e.Column24)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("column24");
            entity.Property(e => e.Correctboard)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("correctboard");
            entity.Property(e => e.Dob).HasColumnName("dob");
            entity.Property(e => e.Emailid)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("emailid");
            entity.Property(e => e.Examtype)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("examtype");
            entity.Property(e => e.Fathername)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("fathername");
            entity.Property(e => e.Gender)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("gender");
            entity.Property(e => e.Mothername)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("mothername");
            entity.Property(e => e.Regno)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("regno");
            entity.Property(e => e.Slno)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("SLNo");
            entity.Property(e => e.Studycenterblock)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("studycenterblock");
            entity.Property(e => e.Studycentercode)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("studycentercode");
            entity.Property(e => e.Studycenterdistrict)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("studycenterdistrict");
            entity.Property(e => e.Studycentername)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("studycentername");
            entity.Property(e => e.Subject1)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("subject1");
            entity.Property(e => e.Subject1ObtainedMarks)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("subject1_obtained_marks");
            entity.Property(e => e.Subject1total)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("subject1total");
            entity.Property(e => e.Subject2)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("subject2");
            entity.Property(e => e.Subject2ObtainedMarks)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("subject2_obtained_marks");
            entity.Property(e => e.Subject2total)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("subject2total");
            entity.Property(e => e.Subject3)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("subject3");
            entity.Property(e => e.Subject4)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("subject4");
            entity.Property(e => e.Subject5)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("subject5");
            entity.Property(e => e.Subject6)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("subject6");
            entity.Property(e => e.Subject7)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("subject7");
            entity.Property(e => e.Subjectcode1)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("subjectcode1");
            entity.Property(e => e.Subjectcode2)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("subjectcode2");
            entity.Property(e => e.Subjectcode3)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("subjectcode3");
            entity.Property(e => e.Subjectcode4)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("subjectcode4");
            entity.Property(e => e.Subjectcode5)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("subjectcode5");
            entity.Property(e => e.Subjectcode6)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("subjectcode6");
            entity.Property(e => e.Subjectcode7)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("subjectcode7");
            entity.Property(e => e.TocExamboard)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("toc_examboard");
            entity.Property(e => e.TocExamyear)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("toc_examyear");
            entity.Property(e => e.Tocsubject1)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("tocsubject1");
            entity.Property(e => e.Tocsubject2)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("tocsubject2");
        });

        modelBuilder.Entity<Bbosedec2024Practicalcentre>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("BBOSEDec 2024_ practicalcentre");

            entity.Property(e => e.CentreCode)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Centre_Code");
            entity.Property(e => e.CentreName)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Centre_Name");
            entity.Property(e => e.StudyCenter)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Study_center");
            entity.Property(e => e.StudyCenterName)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Study_Center_name");
        });

        modelBuilder.Entity<Bbosedec2024fordatabaseTheory>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("BBOSEDEC2024FORDATABASE_THEORY");

            entity.Property(e => e.CenterCode)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("CENTER_CODE");
            entity.Property(e => e.CenterDistName)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("CENTER_DIST_NAME");
            entity.Property(e => e.CenterName)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Center_Name");
            entity.Property(e => e.DistCode)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Dist_code");
            entity.Property(e => e.StudyCenterCode)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Study_Center_Code");
        });

        modelBuilder.Entity<BbosemasterDec2024>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("BBOSEMASTER_DEC_2024");

            entity.Property(e => e.Division)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.DivisionCode)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Division_code");
            entity.Property(e => e.StudyCenterBlock)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Study_Center_Block");
            entity.Property(e => e.StudyCenterCode)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Study_Center_Code");
            entity.Property(e => e.StudyCenterDistrict)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Study_Center_District");
            entity.Property(e => e.StudyCenterName)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Study_Center_Name");
        });

        modelBuilder.Entity<CasteCategoryMst>(entity =>
        {
            entity.HasKey(e => e.PkCasteCategoryId);

            entity.ToTable("CasteCategory_Mst");

            entity.Property(e => e.PkCasteCategoryId).HasColumnName("Pk_CasteCategoryId");
            entity.Property(e => e.CastCategoryAlias)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.CasteCategoryName)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<CollMst>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("coll_mst");

            entity.Property(e => e.Division).HasMaxLength(50);
            entity.Property(e => e.DivisionCode).HasMaxLength(50);
            entity.Property(e => e.IsActive).HasMaxLength(50);
            entity.Property(e => e.PkCollegeId)
                .HasMaxLength(50)
                .HasColumnName("Pk_CollegeId");
            entity.Property(e => e.StudyCenterBlock).HasMaxLength(50);
            entity.Property(e => e.StudyCenterCode).HasMaxLength(50);
            entity.Property(e => e.StudyCenterDistrict).HasMaxLength(50);
            entity.Property(e => e.StudyCenterName).HasMaxLength(250);
        });

        modelBuilder.Entity<CollegeMst>(entity =>
        {
            entity.HasKey(e => e.PkCollegeId);

            entity.ToTable("College_Mst");

            entity.Property(e => e.PkCollegeId).HasColumnName("Pk_CollegeId");
            entity.Property(e => e.Division)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.DivisionCode)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.StudyCenterBlock)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.StudyCenterCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.StudyCenterDistrict)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.StudyCenterName)
                .HasMaxLength(200)
                .IsUnicode(false);
        });

        modelBuilder.Entity<DistrictOrderMst>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("DistrictOrder_MST");

            entity.Property(e => e.DistrictCode).HasColumnName("District_code");
            entity.Property(e => e.DistrictNmae)
                .HasMaxLength(50)
                .HasColumnName("District_Nmae");
        });

        modelBuilder.Entity<ExamTypeMst>(entity =>
        {
            entity.HasKey(e => e.PkExamTypeId);

            entity.ToTable("ExamType_Mst");

            entity.Property(e => e.PkExamTypeId).HasColumnName("Pk_ExamTypeId");
            entity.Property(e => e.ExamType)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ExamTypeAlias)
                .HasMaxLength(10)
                .IsUnicode(false);
        });

        modelBuilder.Entity<ExpulsionBboseexpulsion202418092025>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Expulsion_BBoseexpulsion202418092025");

            entity.Property(e => e.AppearingYear)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("Appearing_Year");
            entity.Property(e => e.CenterCode)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("Center_Code");
            entity.Property(e => e.CopyNo)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("Copy_No");
            entity.Property(e => e.OmrNo)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("OMR_NO");
            entity.Property(e => e.PunishmentAwarded)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("Punishment_awarded");
            entity.Property(e => e.PunishmentCode)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("Punishment_Code");
            entity.Property(e => e.RegNo)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("Reg_No");
            entity.Property(e => e.RollCode)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("Roll_Code");
            entity.Property(e => e.RollNo)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("Roll_No");
            entity.Property(e => e.SlNo)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("Sl_No");
            entity.Property(e => e.Subject).HasMaxLength(50);
            entity.Property(e => e.SubjectCode)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("Subject_Code");
        });

        modelBuilder.Entity<ExpulsionDetail>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Expulsion_Details");

            entity.Property(e => e.Filename)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.InsertedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.RollNumber)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Rollcode)
                .HasMaxLength(20)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Fly11102025DataconInterBboseBboseTheoryFly20251011115422>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Fly_11102025_Datacon_Inter_BBOSE_BBOSE_THEORY_FLY_20251011115422");

            entity.Property(e => e.BarcodeBottom)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("BARCODE_BOTTOM");
            entity.Property(e => e.Newrol)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("NEWROL");
            entity.Property(e => e.Remarks)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("REMARKS");
            entity.Property(e => e.Schcd)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("SCHCD");
            entity.Property(e => e.Subcode)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("SUBCODE");
        });

        modelBuilder.Entity<FlyDetail>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Fly_Details");

            entity.Property(e => e.Filename)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.FlyBarcode)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("Fly_Barcode");
            entity.Property(e => e.InsertedDate).HasColumnType("datetime");
            entity.Property(e => e.Remarks)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.RollNumber)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Rollcode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.SubjectPaperCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.TopBarcode)
                .HasMaxLength(15)
                .IsUnicode(false);
        });

        modelBuilder.Entity<FlyInput>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("FlyInput");

            entity.Property(e => e.BagNo)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.FlyBarcode)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("Fly_Barcode");
            entity.Property(e => e.InsertedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Remarks)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.RollCode)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.RollNumber)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.SubjectCode)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.TopBarcode)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("Top_Barcode");
        });

        modelBuilder.Entity<FlyReceived>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("FlyReceived");

            entity.Property(e => e.BagNo)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.FileName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.FlyBarcode)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("Fly_Barcode");
            entity.Property(e => e.InsertedDate).HasColumnType("datetime");
            entity.Property(e => e.Remarks)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.RollCode)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.RollNumber)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.SubjectCode)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.TopBarcode)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("Top_Barcode");
        });

        modelBuilder.Entity<FlyWantingMailSysaBboseInterFlyWanting16102025>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Fly_wanting_mail_sysa_BBOSE_INTER_FLY_WANTING_16102025");

            entity.Property(e => e.Remarks)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.RollNumber)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.Rollcode)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.SubjectPaperCode)
                .HasMaxLength(150)
                .IsUnicode(false);
        });

        modelBuilder.Entity<GenderMst>(entity =>
        {
            entity.HasKey(e => e.PkGenderId);

            entity.ToTable("Gender_Mst");

            entity.Property(e => e.PkGenderId).HasColumnName("Pk_GenderId");
            entity.Property(e => e.GenderAlias)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.GenderName)
                .HasMaxLength(20)
                .IsUnicode(false);
        });

        modelBuilder.Entity<InactivePageMst>(entity =>
        {
            entity.HasKey(e => e.PkDisabledPageId);

            entity.ToTable("InactivePage_Mst");

            entity.Property(e => e.PkDisabledPageId).HasColumnName("Pk_DisabledPageId");
            entity.Property(e => e.FkRoleId).HasColumnName("Fk_RoleId");
            entity.Property(e => e.PageName)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.PageUrl)
                .HasMaxLength(250)
                .IsUnicode(false);
        });

        modelBuilder.Entity<InputMark>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Input_Marks");

            entity.Property(e => e.AdmissionType)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ExamType)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Fly)
                .HasMaxLength(15)
                .IsUnicode(false);
            entity.Property(e => e.RollNumber)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Rollcode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.SubjectPaperCode)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Lessthanfivesubject>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("lessthanfivesubjects");

            entity.Property(e => e.AdmissionType)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ExamType)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.RegistrationNumber)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<LinkMst>(entity =>
        {
            entity.HasKey(e => e.PkLinkId);

            entity.ToTable("Link_Mst");

            entity.Property(e => e.PkLinkId).HasColumnName("PK_LinkId");
            entity.Property(e => e.LinkMessage)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.LinkName)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.LinkPath)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.RoleName)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<MailForLitho24Page>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("mail_for_litho_24_PAGES");

            entity.Property(e => e.Column1)
                .HasMaxLength(50)
                .HasColumnName("column1");
            entity.Property(e => e.Column10)
                .HasMaxLength(50)
                .HasColumnName("column10");
            entity.Property(e => e.Column11)
                .HasMaxLength(50)
                .HasColumnName("column11");
            entity.Property(e => e.Column12)
                .HasMaxLength(50)
                .HasColumnName("column12");
            entity.Property(e => e.Column13)
                .HasMaxLength(50)
                .HasColumnName("column13");
            entity.Property(e => e.Column14)
                .HasMaxLength(50)
                .HasColumnName("column14");
            entity.Property(e => e.Column15)
                .HasMaxLength(50)
                .HasColumnName("column15");
            entity.Property(e => e.Column16)
                .HasMaxLength(50)
                .HasColumnName("column16");
            entity.Property(e => e.Column17)
                .HasMaxLength(50)
                .HasColumnName("column17");
            entity.Property(e => e.Column18)
                .HasMaxLength(50)
                .HasColumnName("column18");
            entity.Property(e => e.Column19)
                .HasMaxLength(50)
                .HasColumnName("column19");
            entity.Property(e => e.Column2)
                .HasMaxLength(50)
                .HasColumnName("column2");
            entity.Property(e => e.Column20)
                .HasMaxLength(50)
                .HasColumnName("column20");
            entity.Property(e => e.Column21)
                .HasMaxLength(50)
                .HasColumnName("column21");
            entity.Property(e => e.Column22)
                .HasMaxLength(50)
                .HasColumnName("column22");
            entity.Property(e => e.Column23)
                .HasMaxLength(50)
                .HasColumnName("column23");
            entity.Property(e => e.Column24)
                .HasMaxLength(50)
                .HasColumnName("column24");
            entity.Property(e => e.Column25)
                .HasMaxLength(50)
                .HasColumnName("column25");
            entity.Property(e => e.Column26)
                .HasMaxLength(50)
                .HasColumnName("column26");
            entity.Property(e => e.Column27)
                .HasMaxLength(50)
                .HasColumnName("column27");
            entity.Property(e => e.Column28)
                .HasMaxLength(50)
                .HasColumnName("column28");
            entity.Property(e => e.Column29)
                .HasMaxLength(50)
                .HasColumnName("column29");
            entity.Property(e => e.Column3)
                .HasMaxLength(50)
                .HasColumnName("column3");
            entity.Property(e => e.Column30)
                .HasMaxLength(50)
                .HasColumnName("column30");
            entity.Property(e => e.Column31)
                .HasMaxLength(50)
                .HasColumnName("column31");
            entity.Property(e => e.Column32)
                .HasMaxLength(50)
                .HasColumnName("column32");
            entity.Property(e => e.Column33)
                .HasMaxLength(50)
                .HasColumnName("column33");
            entity.Property(e => e.Column34)
                .HasMaxLength(50)
                .HasColumnName("column34");
            entity.Property(e => e.Column35)
                .HasMaxLength(50)
                .HasColumnName("column35");
            entity.Property(e => e.Column36)
                .HasMaxLength(50)
                .HasColumnName("column36");
            entity.Property(e => e.Column37)
                .HasMaxLength(50)
                .HasColumnName("column37");
            entity.Property(e => e.Column38)
                .HasMaxLength(50)
                .HasColumnName("column38");
            entity.Property(e => e.Column39)
                .HasMaxLength(50)
                .HasColumnName("column39");
            entity.Property(e => e.Column4)
                .HasMaxLength(50)
                .HasColumnName("column4");
            entity.Property(e => e.Column40)
                .HasMaxLength(50)
                .HasColumnName("column40");
            entity.Property(e => e.Column41)
                .HasMaxLength(50)
                .HasColumnName("column41");
            entity.Property(e => e.Column42)
                .HasMaxLength(50)
                .HasColumnName("column42");
            entity.Property(e => e.Column5)
                .HasMaxLength(50)
                .HasColumnName("column5");
            entity.Property(e => e.Column6)
                .HasMaxLength(50)
                .HasColumnName("column6");
            entity.Property(e => e.Column7)
                .HasMaxLength(50)
                .HasColumnName("column7");
            entity.Property(e => e.Column8)
                .HasMaxLength(50)
                .HasColumnName("column8");
            entity.Property(e => e.Column9)
                .HasMaxLength(50)
                .HasColumnName("column9");
        });

        modelBuilder.Entity<MarksProcessed>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("MarksProcessed");

            entity.Property(e => e.AdmissionType)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ExamType)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Fly)
                .HasMaxLength(15)
                .IsUnicode(false);
            entity.Property(e => e.ImprovementRemarks)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.IsOldMarks).HasColumnName("isOldMarks");
            entity.Property(e => e.PendingRemarks)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.ResultRemarks)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.RollNumber)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Rollcode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.SubjectPaperCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.SubjectRemarks)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<MarksProcessedBkp22102025>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("MarksProcessed_bkp_22102025");

            entity.Property(e => e.AdmissionType)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ExamType)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Fly)
                .HasMaxLength(15)
                .IsUnicode(false);
            entity.Property(e => e.ImprovementRemarks)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.IsOldMarks).HasColumnName("isOldMarks");
            entity.Property(e => e.PendingRemarks)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.ResultRemarks)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.RollNumber)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Rollcode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.SubjectPaperCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.SubjectRemarks)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<MarksProcessedBkp29102025>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("MarksProcessed_bkp_29102025");

            entity.Property(e => e.AdmissionType)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ExamType)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Fly)
                .HasMaxLength(15)
                .IsUnicode(false);
            entity.Property(e => e.ImprovementRemarks)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.IsOldMarks).HasColumnName("isOldMarks");
            entity.Property(e => e.PendingRemarks)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.ResultRemarks)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.RollNumber)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Rollcode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.SubjectPaperCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.SubjectRemarks)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<MasterDataBbose6072025Class12thnew>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("MasterData_Bbose_6072025_Class12thnew");

            entity.Property(e => e.Address)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.AdmissionType)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Admission_Type");
            entity.Property(e => e.ApplicantName)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Applicant_Name");
            entity.Property(e => e.Category)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.Class)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.DateOfBirth).HasColumnName("Date_of_Birth");
            entity.Property(e => e.EmailId)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Email_ID");
            entity.Property(e => e.ExamSession)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Exam_Session");
            entity.Property(e => e.ExamSubject1)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Exam_Subject_1");
            entity.Property(e => e.ExamSubject1Code)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Exam_Subject_1_Code");
            entity.Property(e => e.ExamSubject1Name)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Exam_Subject_1_Name");
            entity.Property(e => e.ExamSubject2)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Exam_Subject_2");
            entity.Property(e => e.ExamSubject2Code)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Exam_Subject_2_Code");
            entity.Property(e => e.ExamSubject2Name)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Exam_Subject_2_Name");
            entity.Property(e => e.ExamSubject3)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Exam_Subject_3");
            entity.Property(e => e.ExamSubject3Code)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Exam_Subject_3_Code");
            entity.Property(e => e.ExamSubject3Name)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Exam_Subject_3_Name");
            entity.Property(e => e.ExamSubject4)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Exam_Subject_4");
            entity.Property(e => e.ExamSubject4Code)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Exam_Subject_4_Code");
            entity.Property(e => e.ExamSubject4Name)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Exam_Subject_4_Name");
            entity.Property(e => e.ExamSubject5)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Exam_Subject_5");
            entity.Property(e => e.ExamSubject5Code)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Exam_Subject_5_Code");
            entity.Property(e => e.ExamSubject5Name)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Exam_Subject_5_Name");
            entity.Property(e => e.ExamSubject6)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Exam_Subject_6");
            entity.Property(e => e.ExamSubject6Code)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Exam_Subject_6_Code");
            entity.Property(e => e.ExamSubject6Name)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Exam_Subject_6_Name");
            entity.Property(e => e.ExamSubject7)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Exam_Subject_7");
            entity.Property(e => e.ExamSubject7Code)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Exam_Subject_7_Code");
            entity.Property(e => e.ExamSubject7Name)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Exam_Subject_7_Name");
            entity.Property(e => e.ExamType)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Exam_Type");
            entity.Property(e => e.FatherName)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Father_Name");
            entity.Property(e => e.Gender)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.Id)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("ID");
            entity.Property(e => e.MobileNo)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Mobile_No");
            entity.Property(e => e.MotherName)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Mother_Name");
            entity.Property(e => e.NoOfAttempt)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("No_of_Attempt");
            entity.Property(e => e.PreviousExamDetails)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Previous_Exam_Details");
            entity.Property(e => e.RegistrationNo)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Registration_No");
            entity.Property(e => e.RegistrationSession)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Registration_Session");
            entity.Property(e => e.StudyCenterBlock)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Study_Center_Block");
            entity.Property(e => e.StudyCenterCode)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Study_Center_Code");
            entity.Property(e => e.StudyCenterDistrict)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Study_Center_District");
            entity.Property(e => e.StudyCenterName)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Study_Center_Name");
            entity.Property(e => e.Year)
                .HasMaxLength(250)
                .IsUnicode(false);
        });

        modelBuilder.Entity<MismatchRound2Collatior0212th>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Mismatch_round2_COLLATIOR02_12TH");

            entity.Property(e => e.Fr)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("fr");
            entity.Property(e => e.FrAntr)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("fr_antr");
            entity.Property(e => e.FrSsb)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("fr_ssb");
            entity.Property(e => e.Regno)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("regno");
            entity.Property(e => e.Remarks)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("remarks");
            entity.Property(e => e.Roll)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("roll");
            entity.Property(e => e.Rp)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("rp");
            entity.Property(e => e.Rpname)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("rpname");
            entity.Property(e => e.Total)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("total");
            entity.Property(e => e.TotalAntr)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("total_antr");
            entity.Property(e => e.TotalSsb)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("total_ssb");
        });

        modelBuilder.Entity<MismatchRound312thCollationMismatchRound03>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("MismatchRound3_12Th_COLLATION_MISMATCH_ROUND03");

            entity.Property(e => e.Fr)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("fr");
            entity.Property(e => e.FrAntr)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("fr_antr");
            entity.Property(e => e.FrSsb)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("fr_ssb");
            entity.Property(e => e.Regno)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("regno");
            entity.Property(e => e.Remarks)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("remarks");
            entity.Property(e => e.Roll)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("roll");
            entity.Property(e => e.Rp)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("rp");
            entity.Property(e => e.Rpname)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("rpname");
            entity.Property(e => e.Total)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("total");
            entity.Property(e => e.TotalAntr)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("total_antr");
            entity.Property(e => e.TotalSsb)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("total_ssb");
        });

        modelBuilder.Entity<Newcollege>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("newcollege");

            entity.Property(e => e.CollegeCode).HasMaxLength(250);
            entity.Property(e => e.CollegeName).HasMaxLength(250);
            entity.Property(e => e.Email).HasMaxLength(250);
            entity.Property(e => e.FkRoleId)
                .HasMaxLength(250)
                .HasColumnName("Fk_roleId");
            entity.Property(e => e.FullName).HasMaxLength(250);
            entity.Property(e => e.Ipaddress)
                .HasMaxLength(250)
                .HasColumnName("IPAddress");
            entity.Property(e => e.PasswordHash).HasMaxLength(250);
            entity.Property(e => e.PlainTextPassword).HasMaxLength(250);
            entity.Property(e => e.Salt).HasMaxLength(250);
            entity.Property(e => e.UserAgent).HasMaxLength(250);
            entity.Property(e => e.UserId).HasColumnName("UserID");
        });

        modelBuilder.Entity<NotificationMst>(entity =>
        {
            entity.HasKey(e => e.PkNotificationId);

            entity.ToTable("Notification_Mst");

            entity.Property(e => e.PkNotificationId).HasColumnName("Pk_NotificationId");
            entity.Property(e => e.CreatedOn).HasColumnType("datetime");
            entity.Property(e => e.FilePath)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.NotificationType)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<ObjectiveMarksInput>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("ObjectiveMarksInput");

            entity.Property(e => e.BagNo)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Barcode)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.ExceptionRemarks)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.FileName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.InsertedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Remarks)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.RollNumber)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Rollcode)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.SubjectCode)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.TopBarcode)
                .HasMaxLength(20)
                .IsUnicode(false);
        });

        modelBuilder.Entity<ObjectiveMarksReceived>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("ObjectiveMarksReceived");

            entity.Property(e => e.BagNo)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Barcode)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.ExceptionRemarks)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.FileName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.InsertedDate).HasColumnType("datetime");
            entity.Property(e => e.Remarks)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.RollNumber)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Rollcode)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.SubjectCode)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.TopBarcode)
                .HasMaxLength(20)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Omr11102025BboseInterOmrFinalData33554>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("omr_11102025_BBOSE_INTER_OMR_FINAL_DATA_33554");

            entity.Property(e => e.Barcode)
                .HasMaxLength(50)
                .HasColumnName("BARCODE");
            entity.Property(e => e.Newrol)
                .HasMaxLength(50)
                .HasColumnName("NEWROL");
            entity.Property(e => e.Remarks).HasMaxLength(100);
            entity.Property(e => e.Schcd)
                .HasMaxLength(50)
                .HasColumnName("SCHCD");
            entity.Property(e => e.Subcode)
                .HasMaxLength(50)
                .HasColumnName("SUBCODE");
            entity.Property(e => e.TotalMark).HasColumnType("decimal(10, 2)");
        });

        modelBuilder.Entity<Omr11102025MaplesDatum>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Omr_11102025_MAPLES_DATA");

            entity.Property(e => e.Ans)
                .HasMaxLength(100)
                .HasColumnName("ANS");
            entity.Property(e => e.Barcode)
                .HasMaxLength(50)
                .HasColumnName("BARCODE");
        });

        modelBuilder.Entity<OmrDetail>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("OMR_Details");

            entity.Property(e => e.FileName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.InsertedDate).HasColumnType("datetime");
            entity.Property(e => e.OmrBarcode)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("OMR_Barcode");
            entity.Property(e => e.Remarks)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.RollNumber)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Rollcode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.SubjectPaperCode)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<OmrWantingMailSysaBboseInterOmrWantingAttendanceStatus16102025>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("omr_wanting_mail_sysa_BBOSE_INTER_OMR_WANTING_ATTENDANCE_STATUS_16102025");

            entity.Property(e => e.Remarks)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.RollNumber)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Rollcode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.SubjectPaperCode)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<PhotoName>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("photo_names");

            entity.Property(e => e.Column1)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("column1");
            entity.Property(e => e.Column2)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("column2");
            entity.Property(e => e.PhotoPath)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Practical11102025DataconInterBboseBbosePracticalFoil20251011115813>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Practical_11102025_Datacon_Inter_BBOSE_BBOSE_PRACTICAL_FOIL_20251011115813");

            entity.Property(e => e.Barcode)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("BARCODE");
            entity.Property(e => e.Marks)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("MARKS");
            entity.Property(e => e.Newrol)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("NEWROL");
            entity.Property(e => e.Schcd)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("SCHCD");
            entity.Property(e => e.Subcode)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("SUBCODE");
        });

        modelBuilder.Entity<PracticalAttendence>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Practical_Attendence");

            entity.Property(e => e.Absent)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Filename)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.InsertedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Remarks)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.RollNumber)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Rollcode)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.SubjectPaperCode)
                .HasMaxLength(20)
                .IsUnicode(false);
        });

        modelBuilder.Entity<PracticalAttendenceInput>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Practical_Attendence_Input");

            entity.Property(e => e.AbsentRemarks)
                .HasMaxLength(5)
                .IsUnicode(false);
            entity.Property(e => e.ExceptionRemarks)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.FileName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.InsertedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Remarks)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.RollNumber)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Rollcode)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.SubjectCode)
                .HasMaxLength(20)
                .IsUnicode(false);
        });

        modelBuilder.Entity<PracticalAttendenceReceived>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Practical_Attendence_Received");

            entity.Property(e => e.AbsentRemarks)
                .HasMaxLength(5)
                .IsUnicode(false);
            entity.Property(e => e.ExceptionRemarks)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.FileName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.InsertedDate).HasColumnType("datetime");
            entity.Property(e => e.Remarks)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.RollNumber)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Rollcode)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.SubjectCode)
                .HasMaxLength(20)
                .IsUnicode(false);
        });

        modelBuilder.Entity<PracticalAwardInterPracticalAwardFinalData18652>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Practical_award_INTER_PRACTICAL_AWARD_FINAL_DATA_18652");

            entity.Property(e => e.Barcode)
                .HasMaxLength(50)
                .HasColumnName("BARCODE");
            entity.Property(e => e.Mrk)
                .HasMaxLength(2)
                .HasColumnName("MRK");
            entity.Property(e => e.Papercode)
                .HasMaxLength(255)
                .HasColumnName("PAPERCODE");
            entity.Property(e => e.Remarks).HasMaxLength(100);
            entity.Property(e => e.Rollnumber)
                .HasMaxLength(255)
                .HasColumnName("ROLLNUMBER");
            entity.Property(e => e.Studyccode)
                .HasMaxLength(255)
                .HasColumnName("STUDYCCODE");
        });

        modelBuilder.Entity<PracticalAwardMarksReceived>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("PracticalAwardMarksReceived");

            entity.Property(e => e.AwardFileName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.ExceptionRemarks)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.FoilFileName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.InsertedDate).HasColumnType("datetime");
            entity.Property(e => e.Remarks)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.RollCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.RollNumber)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.SubjectCode)
                .HasMaxLength(20)
                .IsUnicode(false);
        });

        modelBuilder.Entity<PracticalCenterDistrict>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("practical_centerDistrict");

            entity.Property(e => e.CentreCode)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Centre_Code");
            entity.Property(e => e.CentreName)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Centre_Name");
            entity.Property(e => e.PracticalCenterDistrict1)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("Practical_center_District");
        });

        modelBuilder.Entity<PracticalDetail>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Practical_Details");

            entity.Property(e => e.Filename)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.InsertedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Remarks)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.RollNumber)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Rollcode)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.SubjectPaperCode)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.TopBarcode)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<PracticalFinalInterPracticalAwardFinalData18696>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Practical_final_INTER_PRACTICAL_AWARD_FINAL_DATA_18696");

            entity.Property(e => e.Barcode)
                .HasMaxLength(50)
                .HasColumnName("BARCODE");
            entity.Property(e => e.Mrk)
                .HasMaxLength(2)
                .HasColumnName("MRK");
            entity.Property(e => e.Newrol)
                .HasMaxLength(255)
                .HasColumnName("NEWROL");
            entity.Property(e => e.Remarks).HasMaxLength(100);
            entity.Property(e => e.Schcd)
                .HasMaxLength(255)
                .HasColumnName("SCHCD");
            entity.Property(e => e.Subcode)
                .HasMaxLength(255)
                .HasColumnName("SUBCODE");
        });

        modelBuilder.Entity<PracticalFoilMarksReceived>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("PracticalFoilMarksReceived");

            entity.Property(e => e.AwardFileName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.ExceptionRemarks)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.FoilFileName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.InsertedDate).HasColumnType("datetime");
            entity.Property(e => e.Remarks)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.RollCode)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.RollNumber)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.SubjectCode)
                .HasMaxLength(20)
                .IsUnicode(false);
        });

        modelBuilder.Entity<PracticalMarksInput>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("PracticalMarksInput");

            entity.Property(e => e.AwardFileName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.ExceptionRemarks)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.FoilFileName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.InsertedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Remarks)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.RollCode)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.RollNumber)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.SubjectCode)
                .HasMaxLength(20)
                .IsUnicode(false);
        });

        modelBuilder.Entity<PracticalTheoryBboseDec2024routine>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("PracticalTheory_BBOSE _DEC_2024Routine");

            entity.Property(e => e.Day)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.Shift)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("shift");
            entity.Property(e => e.SubCode)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.SubId)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.SubName)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.SubType)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.Time)
                .HasMaxLength(250)
                .IsUnicode(false);
        });

        modelBuilder.Entity<PracticalWantingMailSysaBboseInterPracticalWanting16092025>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Practical_wanting_mail_sysa_BBOSE_INTER_PRACTICAL_WANTING_16092025");

            entity.Property(e => e.Marks)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("MARKS");
            entity.Property(e => e.Remarks)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.RollNumber)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.Rollcode)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.SubjectPaperCode)
                .HasMaxLength(150)
                .IsUnicode(false);
        });

        modelBuilder.Entity<PublishedResult>(entity =>
        {
            entity.HasKey(e => e.PkResultPublishedId);

            entity.ToTable("PublishedResult");

            entity.HasIndex(e => new { e.RollNumber, e.DateOfBirth }, "IX_PublishedResults_Roll_DOB");

            entity.Property(e => e.PkResultPublishedId).HasColumnName("Pk_ResultPublishedId");
            entity.Property(e => e.BlockedRemarks)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.FatherName)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.GrandTotal)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ImprovementRemarks)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.MotherName)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.PhotoPath)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.PracticalMarks)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.RegistrationNumber)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ResultRemarks)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.ResultUpdateRemarks)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.RollNumber)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Rollcode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.SignaturePath)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.StudentFullname)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.StudyCenterCodeName)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.SubjectCode)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.SubjectName)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.SubjectRemarks)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.TheoryMarks)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.TotalMarks)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Round112thResultMismatch>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Round1_12TH_RESULT_MISMATCH");

            entity.Property(e => e.Fr)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("fr");
            entity.Property(e => e.FrAntr)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("fr_antr");
            entity.Property(e => e.FrSsb)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("fr_ssb");
            entity.Property(e => e.Regno)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("regno");
            entity.Property(e => e.Remarks)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("remarks");
            entity.Property(e => e.Roll)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("roll");
            entity.Property(e => e.Rp)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("rp");
            entity.Property(e => e.Rpname)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("rpname");
            entity.Property(e => e.Total)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("total");
            entity.Property(e => e.TotalAntr)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("total_antr");
            entity.Property(e => e.TotalSsb)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("total_ssb");
        });

        modelBuilder.Entity<ScrNotificationMst>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Scr_Notification_Mst");

            entity.Property(e => e.CreatedOn).HasColumnType("datetime");
            entity.Property(e => e.FilePath)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.NotificationType)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.PkNotificationId)
                .ValueGeneratedOnAdd()
                .HasColumnName("Pk_NotificationId");
        });

        modelBuilder.Entity<ScrStudentMst>(entity =>
        {
            entity.HasKey(e => e.PkScrutinyId).HasName("PK__Scr_Stud__248D81E602774D50");

            entity.ToTable("Scr_Student_Mst");

            entity.Property(e => e.PkScrutinyId).HasColumnName("Pk_ScrutinyId");
            entity.Property(e => e.ApplicationNumber)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.EmailId)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.FatherName)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.FkCasteCategoryId).HasColumnName("Fk_CasteCategoryId");
            entity.Property(e => e.FkCollegeId).HasColumnName("Fk_CollegeId");
            entity.Property(e => e.FkExamTypeid).HasColumnName("Fk_ExamTypeid");
            entity.Property(e => e.FkGenderId).HasColumnName("Fk_GenderId");
            entity.Property(e => e.MobileNo)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.MotherName)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.PhotoPath)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.RegistrationNumber)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.RollNumber)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.SignaturePath)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.StudentFullName)
                .HasMaxLength(150)
                .IsUnicode(false);
        });

        modelBuilder.Entity<ScrSubjectApplied>(entity =>
        {
            entity.HasKey(e => e.PkSubjectAppIieId).HasName("PK__Scr_Subj__3A235BE92BA76DF3");

            entity.ToTable("Scr_SubjectApplied");

            entity.Property(e => e.PkSubjectAppIieId).HasColumnName("Pk_SubjectAppIieId");
            entity.Property(e => e.FkScrutinyId).HasColumnName("Fk_ScrutinyId");
            entity.Property(e => e.FkSubjectPaperId).HasColumnName("Fk_SubjectPaperId");

            entity.HasOne(d => d.FkScrutiny).WithMany(p => p.ScrSubjectApplieds)
                .HasForeignKey(d => d.FkScrutinyId)
                .HasConstraintName("FK__Scr_Subje__Fk_Sc__318258D2");

            entity.HasOne(d => d.FkSubjectPaper).WithMany(p => p.ScrSubjectApplieds)
                .HasForeignKey(d => d.FkSubjectPaperId)
                .HasConstraintName("FK__Scr_Subje__Fk_Su__32767D0B");
        });

        modelBuilder.Entity<SignName>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Sign_names");

            entity.Property(e => e.Column1)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("column1");
            entity.Property(e => e.Column2)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("column2");
            entity.Property(e => e.SignPath)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<StuMst>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("stu_mst");

            entity.Property(e => e.AadharNumber).HasMaxLength(250);
            entity.Property(e => e.Address).HasMaxLength(250);
            entity.Property(e => e.AdmissionType).HasMaxLength(250);
            entity.Property(e => e.BlockedRemarks).HasMaxLength(250);
            entity.Property(e => e.EmailId).HasMaxLength(250);
            entity.Property(e => e.EnrollnmentNo).HasMaxLength(250);
            entity.Property(e => e.FatherName).HasMaxLength(250);
            entity.Property(e => e.FkCasteCategoryId)
                .HasMaxLength(250)
                .HasColumnName("Fk_CasteCategoryId");
            entity.Property(e => e.FkCollegeId)
                .HasMaxLength(250)
                .HasColumnName("Fk_CollegeId");
            entity.Property(e => e.FkExamTypeId)
                .HasMaxLength(250)
                .HasColumnName("Fk_ExamTypeId");
            entity.Property(e => e.FkGenderId)
                .HasMaxLength(250)
                .HasColumnName("Fk_GenderId");
            entity.Property(e => e.IsBlocked).HasMaxLength(250);
            entity.Property(e => e.MobileNo).HasMaxLength(250);
            entity.Property(e => e.MotherName).HasMaxLength(250);
            entity.Property(e => e.PhotoPath).HasMaxLength(250);
            entity.Property(e => e.PinCode).HasMaxLength(250);
            entity.Property(e => e.PkStudentId)
                .HasMaxLength(250)
                .HasColumnName("Pk_StudentId");
            entity.Property(e => e.PracticalCenterCode).HasMaxLength(250);
            entity.Property(e => e.PracticalCenterName).HasMaxLength(250);
            entity.Property(e => e.RegistrationNumber).HasMaxLength(250);
            entity.Property(e => e.RollNumber).HasMaxLength(250);
            entity.Property(e => e.SignaturePath).HasMaxLength(250);
            entity.Property(e => e.StudentFullName).HasMaxLength(250);
            entity.Property(e => e.StudyCenterCode).HasMaxLength(250);
            entity.Property(e => e.SubjectOrder).HasMaxLength(250);
            entity.Property(e => e.SubjectPaperCode).HasMaxLength(250);
            entity.Property(e => e.TheoryCenterCode).HasMaxLength(250);
            entity.Property(e => e.TheoryCenterName).HasMaxLength(250);
            entity.Property(e => e.UpdatedField).HasMaxLength(250);
        });

        modelBuilder.Entity<StudentMst>(entity =>
        {
            entity.HasKey(e => e.PkStudentId);

            entity.ToTable("Student_Mst");

            entity.HasIndex(e => e.RegistrationNumber, "IX_Student_Mst_RegistrationNo");

            entity.Property(e => e.PkStudentId).HasColumnName("Pk_StudentId");
            entity.Property(e => e.AadharNumber)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Address)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.AdmissionType)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.BlockedRemarks)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.EmailId)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.EnrollnmentNo)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.FatherName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.FkCasteCategoryId).HasColumnName("Fk_CasteCategoryId");
            entity.Property(e => e.FkCollegeId).HasColumnName("Fk_CollegeId");
            entity.Property(e => e.FkExamTypeId).HasColumnName("Fk_ExamTypeId");
            entity.Property(e => e.FkGenderId).HasColumnName("Fk_GenderId");
            entity.Property(e => e.MobileNo)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.MotherName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.PhotoPath)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.PinCode)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.PracticalCenterCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.PracticalCenterName)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.RegistrationNumber)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.RollNumber)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.SignaturePath)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.StudentFullName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.TheoryCenterCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.TheoryCenterName)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.UpdatedField).HasMaxLength(250);

            entity.HasOne(d => d.FkCasteCategory).WithMany(p => p.StudentMsts)
                .HasForeignKey(d => d.FkCasteCategoryId)
                .HasConstraintName("FK_Student_Mst_CasteCategory_Mst");

            entity.HasOne(d => d.FkCollege).WithMany(p => p.StudentMsts)
                .HasForeignKey(d => d.FkCollegeId)
                .HasConstraintName("FK_Student_Mst_College_Mst");

            entity.HasOne(d => d.FkExamType).WithMany(p => p.StudentMsts)
                .HasForeignKey(d => d.FkExamTypeId)
                .HasConstraintName("FK_Student_Mst_ExamType_Mst");

            entity.HasOne(d => d.FkGender).WithMany(p => p.StudentMsts)
                .HasForeignKey(d => d.FkGenderId)
                .HasConstraintName("FK_Student_Mst_Gender_Mst");
        });

        modelBuilder.Entity<StudentMstBkp04082025>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Student_Mst_bkp_04082025");

            entity.Property(e => e.FatherName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.MotherName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.PkStudentId)
                .ValueGeneratedOnAdd()
                .HasColumnName("Pk_StudentId");
            entity.Property(e => e.StudentFullName)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<StudentMstBkp09082025BeforeGoinglive>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Student_Mst_bkp09082025_beforeGoinglive");

            entity.Property(e => e.AadharNumber)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Address)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.AdmissionType)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.BlockedRemarks)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.EmailId)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.EnrollnmentNo)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.FatherName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.FkCasteCategoryId).HasColumnName("Fk_CasteCategoryId");
            entity.Property(e => e.FkCollegeId).HasColumnName("Fk_CollegeId");
            entity.Property(e => e.FkExamTypeId).HasColumnName("Fk_ExamTypeId");
            entity.Property(e => e.FkGenderId).HasColumnName("Fk_GenderId");
            entity.Property(e => e.MobileNo)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.MotherName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.PhotoPath)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.PinCode)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.PkStudentId)
                .ValueGeneratedOnAdd()
                .HasColumnName("Pk_StudentId");
            entity.Property(e => e.PracticalCenterCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.PracticalCenterName)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.RegistrationNumber)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.RollNumber)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.SignaturePath)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.StudentFullName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.TheoryCenterCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.TheoryCenterName)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.UpdatedField).HasMaxLength(250);
        });

        modelBuilder.Entity<StudentSubjectAppliedMst>(entity =>
        {
            entity.HasKey(e => e.PkSubjectAppliedId);

            entity.ToTable("StudentSubjectApplied_Mst");

            entity.Property(e => e.PkSubjectAppliedId).HasColumnName("Pk_SubjectAppliedId");
            entity.Property(e => e.FkStudentId).HasColumnName("Fk_StudentId");
            entity.Property(e => e.FkSubjectPaperId).HasColumnName("Fk_SubjectPaperId");

            entity.HasOne(d => d.FkStudent).WithMany(p => p.StudentSubjectAppliedMsts)
                .HasForeignKey(d => d.FkStudentId)
                .HasConstraintName("FK_StudentSubjectApplied_Mst_Student_Mst");

            entity.HasOne(d => d.FkSubjectPaper).WithMany(p => p.StudentSubjectAppliedMsts)
                .HasForeignKey(d => d.FkSubjectPaperId)
                .HasConstraintName("FK_StudentSubjectApplied_Mst_SubjectPaper_Mst");
        });

        modelBuilder.Entity<StudentSubjectAppliedMstBkp13082025>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("StudentSubjectApplied_Mst_bkp_13082025");

            entity.Property(e => e.FkStudentId).HasColumnName("Fk_StudentId");
            entity.Property(e => e.FkSubjectPaperId).HasColumnName("Fk_SubjectPaperId");
            entity.Property(e => e.PkSubjectAppliedId)
                .ValueGeneratedOnAdd()
                .HasColumnName("Pk_SubjectAppliedId");
        });

        modelBuilder.Entity<SubjectPaperMst>(entity =>
        {
            entity.HasKey(e => e.PkSubjectPaperId);

            entity.ToTable("SubjectPaper_Mst");

            entity.Property(e => e.PkSubjectPaperId).HasColumnName("Pk_SubjectPaperId");
            entity.Property(e => e.PracticalExamDay)
                .HasMaxLength(25)
                .IsUnicode(false);
            entity.Property(e => e.PracticalExamShift)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.PracticalExamTime)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.SubjectPaperCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.SubjectPaperName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.TheoryExamDay)
                .HasMaxLength(25)
                .IsUnicode(false);
            entity.Property(e => e.TheoryExamShift)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.TheoryExamTime)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<SubjectiveAwardMarksReceived>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("SubjectiveAwardMarksReceived");

            entity.Property(e => e.AwardFileName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.BagNo)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.ExceptionRemarks)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.FlyBarcode)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.FoilFileName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.InsertedDate).HasColumnType("datetime");
            entity.Property(e => e.OnlineFilename)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("onlineFilename");
            entity.Property(e => e.Remarks)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.SubjectCode)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.TopBarcode)
                .HasMaxLength(20)
                .IsUnicode(false);
        });

        modelBuilder.Entity<SubjectiveFoilMarksReceived>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("SubjectiveFoilMarksReceived");

            entity.Property(e => e.AwardFileName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.BagNo)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.ExceptionRemarks)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.FlyBarcode)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.FoilFileName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.InsertedDate).HasColumnType("datetime");
            entity.Property(e => e.OnlineFilename)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("onlineFilename");
            entity.Property(e => e.Remarks)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.SubjectCode)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.TopBarcode)
                .HasMaxLength(20)
                .IsUnicode(false);
        });

        modelBuilder.Entity<SubjectiveMarksInput>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("SubjectiveMarksInput");

            entity.Property(e => e.AwardFileName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.BagNo)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.ExceptionRemarks)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.FlyBarcode)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.FoilFileName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.InsertedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.OnlineFilename)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("onlineFilename");
            entity.Property(e => e.Remarks)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.SubjectCode)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.TopBarcode)
                .HasMaxLength(20)
                .IsUnicode(false);
        });

        modelBuilder.Entity<SubjectiveonlineMarksReceived>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("SubjectiveonlineMarksReceived");

            entity.Property(e => e.AwardFileName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.BagNo)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.ExceptionRemarks)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.FlyBarcode)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.FoilFileName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.InsertedDate).HasColumnType("datetime");
            entity.Property(e => e.OnlineFilename)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("onlineFilename");
            entity.Property(e => e.Remarks)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.SubjectCode)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.TopBarcode)
                .HasMaxLength(20)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Subjectmst>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("subjectmst");

            entity.Property(e => e.IsPracticalPaper).HasMaxLength(50);
            entity.Property(e => e.PkSubjectPaperId)
                .HasMaxLength(50)
                .HasColumnName("Pk_SubjectPaperId");
            entity.Property(e => e.PracticalExamDate).HasMaxLength(50);
            entity.Property(e => e.PracticalExamDay).HasMaxLength(50);
            entity.Property(e => e.PracticalExamShift).HasMaxLength(50);
            entity.Property(e => e.PracticalExamTime).HasMaxLength(50);
            entity.Property(e => e.SubjectPaperName).HasMaxLength(50);
            entity.Property(e => e.TheoryExamDay).HasMaxLength(50);
            entity.Property(e => e.TheoryExamShift).HasMaxLength(50);
            entity.Property(e => e.TheoryExamTime).HasMaxLength(50);
        });

        modelBuilder.Entity<TheoryAttendence>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Theory_Attendence");

            entity.Property(e => e.Absent)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Filename)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.InsertedDate).HasColumnType("datetime");
            entity.Property(e => e.Remarks)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.RollNumber)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Rollcode)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.SubjectPaperCode)
                .HasMaxLength(20)
                .IsUnicode(false);
        });

        modelBuilder.Entity<TheoryBboseDec2024routine>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Theory_BBOSE _DEC_2024Routine");

            entity.Property(e => e.Day)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.Shift)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.SubCode)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.SubId)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.SubName)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.SubType)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.Time)
                .HasMaxLength(250)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Theorycenter>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("THEORYCENTER");

            entity.Property(e => e.CenterCode)
                .HasMaxLength(250)
                .HasColumnName("CENTER_CODE");
            entity.Property(e => e.CenterDistName)
                .HasMaxLength(250)
                .HasColumnName("CENTER_DIST_NAME");
            entity.Property(e => e.CenterName)
                .HasMaxLength(250)
                .HasColumnName("Center_Name");
            entity.Property(e => e.DistCode)
                .HasMaxLength(250)
                .HasColumnName("Dist_code");
            entity.Property(e => e.StudyCenterCode)
                .HasMaxLength(250)
                .HasColumnName("Study_Center_Code");
        });

        modelBuilder.Entity<TheroyAttendenceInput>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Theroy_Attendence_Input");

            entity.Property(e => e.AbsentRemarks)
                .HasMaxLength(5)
                .IsUnicode(false);
            entity.Property(e => e.ExceptionRemarks)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.FileName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.InsertedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Remarks)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.RollNumber)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Rollcode)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.SubjectCode)
                .HasMaxLength(20)
                .IsUnicode(false);
        });

        modelBuilder.Entity<TheroyAttendenceReceived>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Theroy_Attendence_Received");

            entity.Property(e => e.AbsentRemarks)
                .HasMaxLength(5)
                .IsUnicode(false);
            entity.Property(e => e.ExceptionRemarks)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.FileName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.InsertedDate).HasColumnType("datetime");
            entity.Property(e => e.Remarks)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.RollNumber)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Rollcode)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.SubjectCode)
                .HasMaxLength(20)
                .IsUnicode(false);
        });

        modelBuilder.Entity<TheroyAwardInterBboseTheoryAwardFinalData33552>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("theroy_award_INTER_BBOSE_THEORY_AWARD_FINAL_DATA_33552");

            entity.Property(e => e.Bagno)
                .HasMaxLength(50)
                .HasColumnName("BAGNO");
            entity.Property(e => e.Barcode).HasMaxLength(50);
            entity.Property(e => e.Evc)
                .HasMaxLength(50)
                .HasColumnName("EVC");
            entity.Property(e => e.Mrk)
                .HasMaxLength(2)
                .HasColumnName("MRK");
            entity.Property(e => e.Qr)
                .HasMaxLength(50)
                .HasColumnName("QR");
            entity.Property(e => e.Remarks).HasMaxLength(100);
            entity.Property(e => e.Subcode)
                .HasMaxLength(50)
                .HasColumnName("SUBCODE");
            entity.Property(e => e.Vbar)
                .HasMaxLength(50)
                .HasColumnName("VBAR");
        });

        modelBuilder.Entity<TheroyFinal15102025BboseInterTheoryConsolidatedAwardFoilOnlineFinaldatum>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Theroy_Final_15102025_BBOSE_INTER_THEORY_CONSOLIDATED_AWARD_FOIL_ONLINE_FINALDATA");

            entity.Property(e => e.Barcode)
                .HasMaxLength(10)
                .HasColumnName("BARCODE");
            entity.Property(e => e.Evc)
                .HasMaxLength(3)
                .HasColumnName("EVC");
            entity.Property(e => e.FinalMark)
                .HasMaxLength(3)
                .HasColumnName("FINAL_MARK");
            entity.Property(e => e.Lithocode)
                .HasMaxLength(10)
                .HasColumnName("LITHOCODE");
            entity.Property(e => e.Qrcode)
                .HasMaxLength(30)
                .HasColumnName("QRCODE");
            entity.Property(e => e.Remarks)
                .HasMaxLength(100)
                .HasColumnName("REMARKS");
            entity.Property(e => e.Subcode)
                .HasMaxLength(3)
                .HasColumnName("SUBCODE");
        });

        modelBuilder.Entity<TheroyFoilInterBboseTheoryFoilFinalData318637108>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("theroy_foil_INTER_BBOSE_THEORY_FOIL_FINAL_DATA_3186_37108");

            entity.Property(e => e.BagNo).HasMaxLength(10);
            entity.Property(e => e.Barcode).HasMaxLength(20);
            entity.Property(e => e.Evc)
                .HasMaxLength(5)
                .HasColumnName("EVC");
            entity.Property(e => e.FoilBarcode)
                .HasMaxLength(20)
                .HasColumnName("Foil_Barcode");
            entity.Property(e => e.Fslno).HasColumnName("FSlno");
            entity.Property(e => e.Mrk)
                .HasMaxLength(3)
                .HasColumnName("MRK");
            entity.Property(e => e.Remarks).HasMaxLength(100);
            entity.Property(e => e.Subcode)
                .HasMaxLength(30)
                .HasColumnName("SUBCODE");
        });

        modelBuilder.Entity<UseMst>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("use_mst");

            entity.Property(e => e.CollegeCode).HasMaxLength(50);
            entity.Property(e => e.CollegeName).HasMaxLength(250);
            entity.Property(e => e.Email).HasMaxLength(50);
            entity.Property(e => e.FkRoleId)
                .HasMaxLength(50)
                .HasColumnName("Fk_roleId");
            entity.Property(e => e.FullName).HasMaxLength(50);
            entity.Property(e => e.Ipaddress)
                .HasMaxLength(1)
                .HasColumnName("IPAddress");
            entity.Property(e => e.PasswordHash).HasMaxLength(200);
            entity.Property(e => e.PlainTextPassword).HasMaxLength(50);
            entity.Property(e => e.Salt).HasMaxLength(50);
            entity.Property(e => e.UserAgent).HasMaxLength(1);
            entity.Property(e => e.UserId)
                .HasMaxLength(50)
                .HasColumnName("UserID");
        });

        modelBuilder.Entity<UserMst>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("PK__User_Mst__1788CCACCE9BA636");

            entity.ToTable("User_Mst");

            entity.Property(e => e.UserId).HasColumnName("UserID");
            entity.Property(e => e.CollegeCode).HasMaxLength(50);
            entity.Property(e => e.CollegeName)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Email).HasMaxLength(255);
            entity.Property(e => e.FkRoleId).HasColumnName("Fk_roleId");
            entity.Property(e => e.FullName).HasMaxLength(255);
            entity.Property(e => e.Ipaddress)
                .HasMaxLength(45)
                .HasColumnName("IPAddress");
            entity.Property(e => e.LoggedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.PasswordHash).HasMaxLength(512);
            entity.Property(e => e.PlainTextPassword).HasMaxLength(255);
            entity.Property(e => e.Salt).HasMaxLength(256);
            entity.Property(e => e.UserAgent).HasMaxLength(1024);
        });

        modelBuilder.Entity<UserRoleMst>(entity =>
        {
            entity.HasKey(e => e.PkRoleId);

            entity.ToTable("UserRole_Mst");

            entity.Property(e => e.PkRoleId).HasColumnName("Pk_RoleId");
            entity.Property(e => e.RoleAlias)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.RoleName)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<ZEromarksinawardpractical>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("zEROMARKSINAWARDPRACTICAL");

            entity.Property(e => e.AwardFileName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.ExceptionRemarks)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.FoilFileName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.InsertedDate).HasColumnType("datetime");
            entity.Property(e => e.Remarks)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.RollCode)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.RollNumber)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.SubjectCode)
                .HasMaxLength(20)
                .IsUnicode(false);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
