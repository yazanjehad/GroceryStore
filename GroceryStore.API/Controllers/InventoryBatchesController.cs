using GroceryStore.Core.Common;
using GroceryStore.Core.DTOs.InventoryBatch;
using GroceryStore.Core.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AppRoles = GroceryStore.Core.Constants.Roles;

namespace GroceryStore.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = AppRoles.Admin)]
public sealed class InventoryBatchesController(IInventoryBatchService batchService, ILocalizationService localization) : ControllerBase
{
    /// <summary>Get inventory batches for a specific product (Admin only).</summary>
    [HttpGet("product/{productId:decimal}")]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<InventoryBatchResponseDto>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    public ActionResult<ApiResponse<IReadOnlyList<InventoryBatchResponseDto>>> GetByProduct([FromRoute] decimal productId)
    {
        var items = batchService.GetByProduct(productId);
        return Ok(ApiResponse<IReadOnlyList<InventoryBatchResponseDto>>.Ok(items, localization.GetMessage("common.found")));
    }

    /// <summary>Get an inventory batch by ID (Admin only).</summary>
    [HttpGet("{id:decimal}")]
    [ProducesResponseType(typeof(ApiResponse<InventoryBatchResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public ActionResult<ApiResponse<InventoryBatchResponseDto>> GetById([FromRoute] decimal id)
    {
        var item = batchService.GetById(id);
        return Ok(ApiResponse<InventoryBatchResponseDto>.Ok(item, localization.GetMessage("common.found")));
    }

    /// <summary>Add a new inventory batch (Admin only).</summary>
    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<decimal>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    public ActionResult<ApiResponse<decimal>> Create([FromBody] CreateInventoryBatchDto input)
    {
        var createdId = batchService.Create(input);
        return CreatedAtAction(
            nameof(GetById),
            new { id = createdId },
            ApiResponse<decimal>.Ok(createdId, localization.GetMessage("common.created")));
    }

    /// <summary>Update an existing inventory batch (Admin only).</summary>
    [HttpPut("{id:decimal}")]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public ActionResult<ApiResponse<object>> Update([FromRoute] decimal id, [FromBody] UpdateInventoryBatchDto input)
    {
        batchService.Update(id, input);
        return Ok(ApiResponse<object>.Ok(null, localization.GetMessage("common.updated")));
    }

    /// <summary>Delete an inventory batch (Admin only).</summary>
    [HttpDelete("{id:decimal}")]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public ActionResult<ApiResponse<object>> Delete([FromRoute] decimal id)
    {
        batchService.Delete(id);
        return Ok(ApiResponse<object>.Ok(null, localization.GetMessage("common.deleted")));
    }
}