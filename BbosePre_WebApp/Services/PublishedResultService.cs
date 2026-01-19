using BbosePre_WebApp.DTO;
using BbosePre_WebApp.EntityModels;
using BbosePre_WebApp.ServiceContracts;
using Microsoft.EntityFrameworkCore;

namespace BbosePre_WebApp.Services
{
    public class PublishedResultService: IPublishedResultService
    {
        public readonly Bbose_PreDatabase _context;
        public PublishedResultService(Bbose_PreDatabase context)
        {

            _context = context;
        }

        public async Task<List<PublishedResultData>> GetByRollAsync(string rollnumber, string dateofBirth)
        {
            try
            {
                // convert incoming dd-MM-yyyy to DateOnly
                DateOnly dob = DateOnly.ParseExact(dateofBirth, "dd-MM-yyyy");

                //var rows = await _context.PublishedResults
                //       .Where(x => x.RollNumber == rollnumber
                //                && x.DateOfBirth == dob
                //                )
                //       .OrderBy(x => x.SubjectRemarks == "PASS" ? 0
                //               : x.SubjectRemarks == "FAIL" ? 1
                //               : x.SubjectRemarks == "ABSENT" ? 2 : 3)
                //       .ThenBy(x => x.SubjectCode)
                //       .ToListAsync();
                var rows = await _context.PublishedResults
       .Where(x => x.RollNumber == rollnumber
                && x.DateOfBirth == dob
                && x.IsBlocked == null
       )
       .OrderBy(x => x.SubjectRemarks == "PASS" ? 0
               : x.SubjectRemarks == "FAIL" ? 1
               : x.SubjectRemarks == "ABSENT" ? 2 : 3)
       .ThenBy(x => x.SubjectCode)
       .ToListAsync();

                if (rows == null || rows.Count == 0)
                    return new List<PublishedResultData>();

                var result = rows.Select(row => new PublishedResultData
                {
                    // int
                    TheoryMarks = row.TheoryMarks,
                    PracticalMarks = row.PracticalMarks,
                    TotalMarks = row.TotalMarks,
                    GrandTotal = row.GrandTotal,

                    // string
                    Rollcode = row.Rollcode,
                    RollNumber = row.RollNumber,
                    RegistrationNumber = row.RegistrationNumber,
                    StudentFullname = row.StudentFullname,
                    FatherName = row.FatherName,
                    MotherName = row.MotherName,
                    PhotoPath = row.PhotoPath,
                    SignaturePath = row.SignaturePath,
                    StudyCenterCodeName = row.StudyCenterCodeName,
                    SubjectCode = row.SubjectCode,
                    SubjectName = row.SubjectName,
                    SubjectRemarks = row.SubjectRemarks,
                    ResultRemarks = row.ResultRemarks,
                    ImprovementRemarks = row.ImprovementRemarks,
                    BlockedRemarks = row.BlockedRemarks,
                    ResultUpdateRemarks = row.ResultUpdateRemarks,

                    // bool?
                    IsOldMarks = row.IsOldMarks,
                    IsBlocked = row.IsBlocked,
                    IsResultUpdate = row.IsResultUpdate,

                    // DateTime?
                    DateOfBirth = row.DateOfBirth?.ToString("dd/MM/yyyy"),
                    ResultPublishedDate = row.ResultPublishedDate?.ToString("dd/MM/yyyy")

                }).ToList();
               
                return result;
            }
            catch (Exception ex)
            {
                // optional: log ex.Message if you have ILogger
                // _logger.LogError(ex, "Error fetching Published Result");

                return new List<PublishedResultData>(); // fallback safe return
            }
        }

    }
}
