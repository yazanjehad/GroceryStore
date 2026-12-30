namespace GroceryStore.Core.DTOs.Roles;

public sealed record CreateRoleDto(string Name);
public sealed record UpdateRoleDto(string Name);
public sealed record RoleResponseDto(int RoleId, string Name);
