using GroceryStore.Core.Constants;
using GroceryStore.Core.DTOs.Roles;
using GroceryStore.Core.Models;
using GroceryStore.Core.Repository;
using GroceryStore.Core.Services;

namespace GroceryStore.Infra.Services;

public sealed class RoleService(IRoleRepository roles) : IRoleService
{
    public IReadOnlyList<RoleResponseDto> GetAll() => roles.GetAll().Select(ToResponse).ToList();

    public RoleResponseDto GetById(int roleId) =>
        ToResponse(roles.GetById(roleId) ?? throw new KeyNotFoundException());

    public RoleResponseDto Create(CreateRoleDto input)
    {
        var name = input.Name.Trim();
        name = Roles.All.FirstOrDefault(role => role.Equals(name, StringComparison.OrdinalIgnoreCase)) ?? name;
        return new RoleResponseDto(roles.Create(name), name);
    }

    public void Update(int roleId, UpdateRoleDto input)
    {
        var current = GetById(roleId);
        var name = input.Name.Trim();
        if (!string.Equals(current.Name, name, StringComparison.Ordinal) &&
            (IsBuiltIn(current.Name) || IsBuiltIn(name)))
            throw new ArgumentException("Built-in roles cannot be renamed.", nameof(input));

        if (roles.Update(roleId, name) == 0)
            throw new KeyNotFoundException();
    }

    public void Delete(int roleId)
    {
        if (IsBuiltIn(GetById(roleId).Name))
            throw new ArgumentException("Built-in roles cannot be deleted.", nameof(roleId));

        if (roles.Delete(roleId) == 0)
            throw new KeyNotFoundException();
    }

    private static bool IsBuiltIn(string name) => Roles.All.Contains(name, StringComparer.OrdinalIgnoreCase);

    private static RoleResponseDto ToResponse(Role role) => new((int)role.RoleId, role.RoleName);
}
