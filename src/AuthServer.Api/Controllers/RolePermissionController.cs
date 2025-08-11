using AuthServer.Application.Data;
using AuthServer.Domain.Entities;
using AuthServer.Infrastructure.Auth.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AuthServer.Api.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class RolePermissionController(ApplicationDbContext context) : ControllerBase
    {
        private readonly ApplicationDbContext _context = context;
        [HttpPost]
        public async Task<IActionResult> AddPermissionToRole([FromBody] RolePermissionDto request)
        {
            var exists = await _context.RolePermissions
               .AnyAsync(rp => rp.RoleId == request.RoleId && rp.Permission == request.PermissionName);

            if (exists)
                return BadRequest("Permission already assigned to role");

            _context.RolePermissions.Add(new RolePermission()
            {
                Permission = request.PermissionName,
                RoleId = request.RoleId
            });

            await _context.SaveChangesAsync();
            return Ok("Permission assigned");
        }
        [HttpPost]
        public async Task<IActionResult> RemovePermissionFromRole([FromBody] RolePermission request)
        {
            var entity = await _context.RolePermissions
                .FirstOrDefaultAsync(rp => rp.RoleId == request.RoleId && rp.Permission == request.Permission);

            if (entity == null)
                return NotFound("Permission not found for role");

            _context.RolePermissions.Remove(entity);
            await _context.SaveChangesAsync();
            return Ok("Permission removed");
        }
        [HttpGet("{roleId}")]
        public async Task<IActionResult> GetPermissionsForRole(Guid roleId)
        {
            var permissions = await _context.RolePermissions
                                                .Where(rp => rp.RoleId == roleId)
                                                .Select(rp => rp.Permission)
                                                .ToListAsync();

            return Ok(permissions);
        }
    }
}