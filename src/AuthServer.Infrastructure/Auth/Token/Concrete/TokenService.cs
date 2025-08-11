using AuthServer.Application.Data;
using AuthServer.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Runtime.CompilerServices;
using System.Security.Claims;

namespace AuthServer.Infrastructure.Auth.Token.Concrete;

public class TokenService(IConfiguration config, 
                          UserManager<ApplicationUser> userManager, ApplicationDbContext context) : ITokenService
{
    private readonly IConfiguration config = config;
    private readonly UserManager<ApplicationUser> _userManager = userManager;
    private readonly ApplicationDbContext _context = context;

    public async Task<string> GenerateAccessToken(ApplicationUser user)
    {
        var userRoles = await _userManager.GetRolesAsync(user);
        var userClaims = await _userManager.GetClaimsAsync(user);

        var claims = new List<Claim>
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.Email, user.Email ?? "Unknown"),
            new Claim("fullName", user.FullName ?? "")
        };

        claims.AddRange(userRoles.Select(role => new Claim(ClaimTypes.Role, role)));

        foreach (var role in userRoles)
        {
            var rolePermissions = await _context.RolePermissions
                                                   .Where(rp => rp.Role.Name == role)
                                                   .Select(rp => rp.Permission)
                                                   .ToListAsync();

            claims.AddRange(rolePermissions.Select(p => new Claim("permission", p)));
        }


        var key = new SymmetricSecurityKey(System.Text.Encoding.UTF8.GetBytes(config["Jwt:Key"]));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: config["Jwt:Issuer"],
            audience: config["Jwt:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(Convert.ToDouble(config["Jwt:AccessTokenExpiration"])),
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
