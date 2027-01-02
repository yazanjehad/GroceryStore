using GroceryStore.Core.Common;
using GroceryStore.Core.DTOs.Unit;
using GroceryStore.Core.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AppRoles = GroceryStore.Core.Constants.Roles;

namespace GroceryStore.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class UnitsController(IUnitService unitService) : ControllerBase
{
    /// <summary>Get all units (Public).</summary>
    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<UnitResponseDto>>), StatusCodes.Status200OK)]
    public ActionResult<ApiResponse<IReadOnlyList<UnitResponseDto>>> GetAll()
    {
        var items = unitService.GetAll();
        return Ok(ApiResponse<IReadOnlyList<UnitResponseDto>>.Ok(items));
    }

    /// <summary>Get a unit by ID (Public).</summary>
    [HttpGet("{id:int}")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ApiResponse<UnitResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public ActionResult<ApiResponse<UnitResponseDto>> GetById([FromRoute] int id)
    {
        var item = unitService.GetById(id);
        return Ok(ApiResponse<UnitResponseDto>.Ok(item));
    }

    /// <summary>Create a new unit (Admin only).</summary>
    [HttpPost]
    [Authorize(Roles = AppRoles.Admin)]
    [ProducesResponseType(typeof(ApiResponse<UnitResponseDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    public ActionResult<ApiResponse<UnitResponseDto>> Create([FromBody] CreateUnitDto input)
    {
        var created = unitService.Create(input);
        return CreatedAtAction(
            nameof(GetById),
            new { id = created.UnitId },
            ApiResponse<UnitResponseDto>.Ok(created, "common.created"));
    }

    /// <summary>Update an existing unit (Admin only).</summary>
    [HttpPut("{id:int}")]
    [Authorize(Roles = AppRoles.Admin)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public ActionResult<ApiResponse<object>> Update([FromRoute] int id, [FromBody] UpdateUnitDto input)
    {
        unitService.Update(id, input);
        return Ok(ApiResponse<object>.Ok(null, "common.updated"));
    }

    /// <summary>Delete a unit (Admin only).</summary>
    [HttpDelete("{id:int}")]
    [Authorize(Roles = AppRoles.Admin)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public ActionResult<ApiResponse<object>> Delete([FromRoute] int id)
    {
        unitService.Delete(id);
        return Ok(ApiResponse<object>.Ok(null, "common.deleted"));
    }
}