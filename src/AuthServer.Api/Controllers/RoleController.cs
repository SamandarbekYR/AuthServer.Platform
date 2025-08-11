using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AuthServer.Api.Controllers;

[Route("api/[controller]/[action]")]
[ApiController]
public class RoleController(RoleManager<IdentityRole<Guid>> roleManager) : ControllerBase
{
    private readonly RoleManager<IdentityRole<Guid>> _roleManager = roleManager;
    [HttpGet]
    public async Task<IActionResult> GetRoles()
    {
        var roles = await _roleManager.Roles.ToListAsync();
        return Ok(roles);
    }
    [HttpPost]
    public async Task<IActionResult> CreateRole([FromBody] string roleName)
    {
        if (await _roleManager.RoleExistsAsync(roleName))
            return BadRequest("Role already exists");

        var result = await _roleManager.CreateAsync(new IdentityRole<Guid>(roleName));
        return result.Succeeded ? Ok("Role created") : BadRequest(result.Errors);
    }
}
