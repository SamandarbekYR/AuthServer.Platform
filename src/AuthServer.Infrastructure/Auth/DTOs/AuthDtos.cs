namespace AuthServer.Infrastructure.Auth.DTOs;

public record RegisterRequestDto(string FullName, string UserName, string Email, string Password);

public record LoginRequestDto(string Email, string Password);

public record AssignRoleDto(Guid UserId, Guid RoleId);

public record RolePermissionDto(Guid RoleId, string PermissionName);
