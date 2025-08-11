using AuthServer.Application.Data;
using AuthServer.Domain.Entities;
using AuthServer.Infrastructure.Auth.DTOs;
using AuthServer.Infrastructure.Auth.Token.Concrete;
using Duende.IdentityServer.Services;
using Microsoft.AspNetCore.Identity;

namespace AuthServer.Infrastructure.Auth.Concrete;

public class AuthService(UserManager<ApplicationUser> userManager,
                         Token.Concrete.ITokenService tokenService) : IAuthService
{
    private readonly UserManager<ApplicationUser> _userManager = userManager;
    private readonly Token.Concrete.ITokenService _tokenService = tokenService;

    public async Task<string> LoginAsync(LoginRequestDto request)
    {
        var user = await _userManager.FindByEmailAsync(request.Email);
        if (user == null || !await _userManager.CheckPasswordAsync(user, request.Password))
            throw new Exception("Invalid credentials");

        return await _tokenService.GenerateAccessToken(user);
    }

    public Task LogoutAsync(string userId)
    {
        throw new NotImplementedException();
    }

    public Task<string> RefreshTokenAsync(string refreshToken)
    {
        throw new NotImplementedException();
    }

    public async Task<string> RegisterAsync(RegisterRequestDto request)
    {
        var user = new ApplicationUser
        {
            UserName = request.UserName,
            Email = request.Email,
            FullName = request.FullName
        };

        var result = await _userManager.CreateAsync(user, request.Password);
        if (!result.Succeeded)
            throw new Exception("Register error: " + string.Join(", ", result.Errors.Select(x => x.Description)));

        return await _tokenService.GenerateAccessToken(user);
    }
}
