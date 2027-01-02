using GroceryStore.Core.Common;
using GroceryStore.Core.DTOs.Category;
using GroceryStore.Core.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AppRoles = GroceryStore.Core.Constants.Roles;

namespace GroceryStore.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class CategoriesController(ICategoryService categoryService, ILocalizationService localization) : ControllerBase
{
    /// <summary>Get all categories (Public).</summary>
    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<CategoryDto>>), StatusCodes.Status200OK)]
    public ActionResult<ApiResponse<IReadOnlyList<CategoryDto>>> GetAll()
    {
        var items = categoryService.GetAll();
        return Ok(ApiResponse<IReadOnlyList<CategoryDto>>.Ok(items));
    }

    /// <summary>Get a category by ID (Public).</summary>
    [HttpGet("{id:int}")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ApiResponse<CategoryDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public ActionResult<ApiResponse<CategoryDto>> GetById([FromRoute] int id)
    {
        var item = categoryService.GetById(id);
        return Ok(ApiResponse<CategoryDto>.Ok(item));
    }

    /// <summary>Create a new category (Admin only).</summary>
    [HttpPost]
    [Authorize(Roles = AppRoles.Admin)]
    [ProducesResponseType(typeof(ApiResponse<CategoryDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    public ActionResult<ApiResponse<CategoryDto>> Create([FromBody] CreateCategoryDto input)
    {
        var created = categoryService.Create(input);
        return CreatedAtAction(
            nameof(GetById),
            new { id = created.CategoryId },
            ApiResponse<CategoryDto>.Ok(created, "common.created", localization.GetMessage("common.created")));
    }

    /// <summary>Update an existing category (Admin only).</summary>
    [HttpPut("{id:int}")]
    [Authorize(Roles = AppRoles.Admin)]
    [ProducesResponseType(typeof(ApiResponse<CategoryDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public ActionResult<ApiResponse<object>> Update([FromRoute] int id, [FromBody] UpdateCategoryDto input)
    {
        categoryService.Update(id, input);
        return Ok(ApiResponse<object>.Ok(null, "common.updated", localization.GetMessage("common.updated")));
    }

    /// <summary>Delete a category (Admin only).</summary>
    [HttpDelete("{id:int}")]
    [Authorize(Roles = AppRoles.Admin)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public ActionResult<ApiResponse<object>> Delete([FromRoute] int id)
    {
        categoryService.Delete(id);
        return Ok(ApiResponse<object>.Ok(null, "common.deleted", localization.GetMessage("common.deleted")));
    }
}