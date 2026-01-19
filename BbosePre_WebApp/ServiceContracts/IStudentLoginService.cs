using BbosePre_WebApp.DTO;

namespace BbosePre_WebApp.ServiceContracts
{
    public interface IStudentLoginService
    {
        Task<CandidateLoginResult> ValidateCandidateAsync(string registrationNo, string dateOfBirthFormatted);
    }
}
