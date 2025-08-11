using AuthServer.Api.Atributes;
using AuthServer.Application.Data;
using AuthServer.Domain.Entities;
using AuthServer.Infrastructure.Auth.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AuthServer.Api.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class UserController(UserManager<ApplicationUser> userManager,
                                RoleManager<IdentityRole<Guid>> roleManager) : ControllerBase
    {
        private readonly UserManager<ApplicationUser> _userManager = userManager;
        private readonly RoleManager<IdentityRole<Guid>> _roleManager = roleManager;
        
        [HasPermission("GetUser")]
        [HttpGet]
        public IActionResult GetUsers()
        {
            var users = _userManager.Users.Select(u => new
            {
                u.Id,
                u.Email,
                u.FullName
            });

            return Ok(users);
        }

        [HttpPost]
        public async Task<IActionResult> AssignRole([FromBody] AssignRoleDto dto)
        {
            var user = await _userManager.FindByIdAsync(dto.UserId.ToString());
            if (user == null) return NotFound("User not found");

            var role = await _roleManager.FindByIdAsync(dto.RoleId.ToString());
            if (role == null) return NotFound("Role not found");

            var result = await _userManager.AddToRoleAsync(user, role.Name);
            return result.Succeeded ? Ok("Role assigned") : BadRequest(result.Errors);
        }
        
        [HttpPost]
        public async Task<IActionResult> RemoveRole([FromBody] AssignRoleDto dto)
        {
            var user = await _userManager.FindByIdAsync(dto.UserId.ToString());
            if (user == null) return NotFound("User not found");
            var role = await _roleManager.FindByIdAsync(dto.RoleId.ToString());
            if (role == null) return NotFound("Role not found");

            var result = await _userManager.RemoveFromRoleAsync(user, role.Name);
            return result.Succeeded ? Ok("Role removed") : BadRequest(result.Errors);
        }
        [HttpGet("{userId}/permissions")]
        public async Task<IActionResult> GetUserPermissions(Guid userId, [FromServices] ApplicationDbContext context)
        {
            var user = await _userManager.FindByIdAsync(userId.ToString());
            if (user == null) return NotFound("User not found");

            var roles = await _userManager.GetRolesAsync(user);

            var permissions = await context.RolePermissions
                .Where(rp => roles.Contains(rp.Role.Name))
                .Select(rp => rp.Permission)
                .Distinct()
                .ToListAsync();

            return Ok(permissions);
        }
    }
}