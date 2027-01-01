using GroceryStore.Core.Common;
using GroceryStore.Core.Constants;
using GroceryStore.Core.DTOs.Roles;
using GroceryStore.Core.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GroceryStore.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = Roles.Admin)]
public sealed class RolesController(
    IRoleService roleService,
    ILocalizationService localization) : ControllerBase
{
    /// <summary>Get all roles.</summary>
    [HttpGet]
    public ActionResult<ApiResponse<IReadOnlyList<RoleResponseDto>>> GetAll()
    {
        var data = roleService.GetAll();
        return Ok(ApiResponse<IReadOnlyList<RoleResponseDto>>.Ok(
            data,
            messageKey: "common.success",
            message: localization.GetMessage("common.success")));
    }
    /// <summary>Get a role by id.</summary>
    [HttpGet("{roleId:int}")]
    public ActionResult<ApiResponse<RoleResponseDto>> GetById(int roleId)
    {
        var data = roleService.GetById(roleId);
        return Ok(ApiResponse<RoleResponseDto>.Ok(
            data,
            messageKey: "common.success",
            message: localization.GetMessage("common.success")));
    }
    /// <summary>Create a new role.</summary>
    [HttpPost]
    public ActionResult<ApiResponse<RoleResponseDto>> Create([FromBody] CreateRoleDto input)
    {
        var data = roleService.Create(input);
        return CreatedAtAction(nameof(GetById), new { roleId = data.RoleId },
            ApiResponse<RoleResponseDto>.Ok(
                data,
                messageKey: "common.success",
                message: localization.GetMessage("common.success")));
    }
    /// <summary>Update an existing role name.</summary>
    [HttpPut("{roleId:int}")]
    public ActionResult<ApiResponse<object>> Update(int roleId, [FromBody] UpdateRoleDto input)
    {
        roleService.Update(roleId, input);
        return Ok(ApiResponse<object>.Ok(
            null!,
            messageKey: "common.success",
            message: localization.GetMessage("common.success")));
    }
    /// <summary>Delete a non-built-in role.</summary>
    [HttpDelete("{roleId:int}")]
    public ActionResult<ApiResponse<object>> Delete(int roleId)
    {
        roleService.Delete(roleId);
        return Ok(ApiResponse<object>.Ok(
            null!,
            messageKey: "common.success",
            message: localization.GetMessage("common.success")));
    }
}