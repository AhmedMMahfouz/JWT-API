using JWTAuthentication.DTO;

namespace JWTAuthentication.Services
{
    public interface IAccountServices
    {
        Task<RegistrationResultDTO> RegisterUserAsync(RegestrationDTO model);
         Task<AuthenticationDTo> LoginAsync(LoginDTO model);

        Task<AuthenticationDTo> RefreshTokenAsync(string refreshToken);


    }
}
