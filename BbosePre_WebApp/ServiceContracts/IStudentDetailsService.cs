using BbosePre_WebApp.DTO;
using BbosePre_WebApp.EntityModels;
using BbosePre_WebApp.ViewModels;

namespace BbosePre_WebApp.ServiceContracts
{
    public interface IStudentDetailsService
    {
        Task<List<StudentBasicInfoDto>> GetStudentsByCollegeCodeAsync(string collegeCode);
        Task<StudentDetailsDto?> GetStudentDetailsByRegistrationNoAsync(string regNo);
        Task<(bool IsSuccess, string Message)> UpdateStudentAsync(StudentDetailsDto dto, IFormFile? photoFile, IFormFile? signFile);
        Task<StudentPreviewViewModel?> GetStudentPreviewAsync(string regNo);
        Task<List<CasteCategoryMst>> GetAllCasteCategoriesAsync();
        Task<List<GenderMst>> GetAllGendersAsync();

        Task<( string PhotoPath,string SignPath)> GetPhotoSignPath(string regno);
    }
}
