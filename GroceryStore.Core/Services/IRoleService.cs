using GroceryStore.Core.DTOs.Roles;

namespace GroceryStore.Core.Services;

public interface IRoleService
{
    IReadOnlyList<RoleResponseDto> GetAll();
    RoleResponseDto GetById(int roleId);
    RoleResponseDto Create(CreateRoleDto input);
    void Update(int roleId, UpdateRoleDto input);
    void Delete(int roleId);
}
