using BbosePre_WebApp.DTO;
using BbosePre_WebApp.EntityModels;
using BbosePre_WebApp.ViewModels;

namespace BbosePre_WebApp.ServiceContracts
{
    public interface IAccountService
    {
        Task<bool> RegisterUserAsync(RegisterViewModel model);
        Task<AuthenticationResponse> ValidateUserAsync(LoginViewModel model);
    }

}
