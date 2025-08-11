using AuthServer.Domain.Entities;

namespace AuthServer.Infrastructure.Auth.Token.Concrete;

public interface ITokenService
{
    Task<string> GenerateAccessToken(ApplicationUser user);
}
