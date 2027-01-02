using System.Security.Claims;
using GroceryStore.Core.Common;
using GroceryStore.Core.DTOs.OrderItem;
using GroceryStore.Core.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AppRoles = GroceryStore.Core.Constants.Roles;

namespace GroceryStore.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public sealed class OrderItemsController(
    IOrderItemService orderItemService,
    IOrderService orderService,
    ILocalizationService localization) : ControllerBase
{
    /// <summary>Get all items for a specific order (Owner or Admin).</summary>
    [HttpGet("order/{orderId:int}")]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<OrderItemResponseDto>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public ActionResult<ApiResponse<IReadOnlyList<OrderItemResponseDto>>> GetByOrderId([FromRoute] int orderId)
    {
        var order = orderService.GetById(orderId);
        if (!CanAccessOrder(order.UserId))
            return Forbid();

        var items = orderItemService.GetByOrderId(orderId);
        return Ok(ApiResponse<IReadOnlyList<OrderItemResponseDto>>.Ok(items, localization.GetMessage("common.found")));
    }

    /// <summary>Get an order item by ID (Owner or Admin).</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<OrderItemResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public ActionResult<ApiResponse<OrderItemResponseDto>> GetById([FromRoute] int id)
    {
        var item = orderItemService.GetById(id);
        var order = orderService.GetById(item.OrderId);

        if (!CanAccessOrder(order.UserId))
            return Forbid();

        return Ok(ApiResponse<OrderItemResponseDto>.Ok(item, localization.GetMessage("common.found")));
    }

    /// <summary>Add a new item to an editable order (Admin only).</summary>
    [HttpPost]
    [Authorize(Roles = AppRoles.Admin)]
    [ProducesResponseType(typeof(ApiResponse<int>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public ActionResult<ApiResponse<int>> Create([FromBody] CreateOrderItemDto dto)
    {
        var created = orderItemService.Create(dto);
        return CreatedAtAction(
            nameof(GetByOrderId),
            new { orderId = dto.OrderId },
            ApiResponse<int>.Ok(created, localization.GetMessage("common.created")));
    }

    /// <summary>Update an order item quantity (Admin only).</summary>
    [HttpPut("{id:int}")]
    [Authorize(Roles = AppRoles.Admin)]
    [ProducesResponseType(typeof(ApiResponse<int>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public ActionResult<ApiResponse<int>> Update([FromRoute] int id, [FromBody] UpdateOrderItemDto dto)
    {
        if (id != dto.OrderItemId)
            return BadRequest(ApiResponse<int>.Fail("common.validation_failed"));

        var updated = orderItemService.Update(dto);
        return Ok(ApiResponse<int>.Ok(updated, localization.GetMessage("common.updated")));
    }

    /// <summary>Delete an order item (Admin only).</summary>
    [HttpDelete("{id:int}")]
    [Authorize(Roles = AppRoles.Admin)]
    [ProducesResponseType(typeof(ApiResponse<int>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public ActionResult<ApiResponse<int>> Delete([FromRoute] int id)
    {
        var deleted = orderItemService.Delete(id);
        return Ok(ApiResponse<int>.Ok(deleted, localization.GetMessage("common.deleted")));
    }

    private bool CanAccessOrder(decimal? orderUserId)
    {
        if (User.IsInRole(AppRoles.Admin))
            return true;

        var raw = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub");
        return orderUserId is not null && decimal.TryParse(raw, out var currentUserId) && orderUserId == currentUserId;
    }
}