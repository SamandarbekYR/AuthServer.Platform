using Microsoft.AspNetCore.Identity;

namespace AuthServer.Domain.Entities;

public class RolePermission
{
    public Guid Id { get; set; }
    public Guid RoleId { get; set; }
    public string Permission { get; set; } = string.Empty;
    public IdentityRole<Guid> Role { get; set; } = null!;
}
