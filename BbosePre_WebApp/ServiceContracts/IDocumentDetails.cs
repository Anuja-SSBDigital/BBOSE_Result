using BbosePre_WebApp.EntityModels;
using BbosePre_WebApp.ViewModels;

namespace BbosePre_WebApp.ServiceContracts
{
    public interface IDocumentDetails
    {
        Task<AdmitCardViewModel?> GetStudentDocumentDetailsAsync(string regNo);
        Task<AdmitCardViewModel?> GetStudentDocumentDetailsPracticalAsync(string regNo);
        Task<AdmitCardViewModel?> GetStudentDocumentDetailsTheoryAsync(string regNo);
        Task<List<AdmitCardViewModel?>> GetAllStudentDocumentDetailsAsync(string CollegeCode);
        Task<List<AdmitCardViewModel?>> GetAllStudentDocumentDetailsTheoryAsync(string CollegeCode);
        Task<List<AdmitCardViewModel?>> GetAllStudentDocumentDetailsPracticalAsync(string CollegeCode);
        Task<List<ActiveDocumentsLink>> GetActiveDocumentLinksAsync();
        Task<List<NotificationMst>>GetActiveNotificationAsync();
        Task<List<ScrNotificationMst>> GetActiveNotificationScrutinyAsync();
        Task UpdateStudentDownloadAsync(string registrationNumber, string admitCardType);
        Task UpdateCollegeDownloadAsync(string registrationNumber, string admitCardType);
        Task UpdateCollegeDownloadForAllAsync(string collegeCode, string admitCardType);
        


    }
}
