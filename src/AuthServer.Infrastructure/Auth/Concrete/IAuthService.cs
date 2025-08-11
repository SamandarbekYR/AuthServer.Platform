using AuthServer.Infrastructure.Auth.DTOs;

namespace AuthServer.Infrastructure.Auth.Concrete;

public interface IAuthService
{
    Task<string> RegisterAsync(RegisterRequestDto request);
    Task<string> LoginAsync(LoginRequestDto request);
    Task<string> RefreshTokenAsync(string refreshToken);
    Task LogoutAsync(string userId);
}
