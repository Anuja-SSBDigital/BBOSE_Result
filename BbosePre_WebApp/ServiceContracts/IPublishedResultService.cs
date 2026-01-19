using BbosePre_WebApp.DTO;

namespace BbosePre_WebApp.ServiceContracts
{
    public interface IPublishedResultService
    {

        Task<List<PublishedResultData>> GetByRollAsync(string rollnumber, string dateofBirth);

    }
}
