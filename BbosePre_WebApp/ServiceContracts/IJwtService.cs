using BbosePre_WebApp.DTO;

namespace BbosePre_WebApp.ServiceContracts
{
    public interface IJwtService
    {
        AuthenticationResponse CreateJwtToken(ApplicationUser user);
    }
}
