using System.Security.Claims;
using GroceryStore.Core.Common;
using GroceryStore.Core.DTOs.Order;
using GroceryStore.Core.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AppRoles = GroceryStore.Core.Constants.Roles;

namespace GroceryStore.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class OrdersController(IOrderService orderService, ILocalizationService localization) : ControllerBase
{
    /// <summary>Create a new order (Guest or authenticated user).</summary>
    [HttpPost]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ApiResponse<decimal>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    public ActionResult<ApiResponse<decimal>> Create([FromBody] CreateOrderDto input)
    {
        var userId = TryGetCurrentUserId();
        var orderId = orderService.Create(input, userId);

        return CreatedAtAction(
            nameof(GetById),
            new { id = orderId },
            ApiResponse<decimal>.Ok(orderId, localization.GetMessage("common.created")));
    }

    /// <summary>Get all orders (Admin only).</summary>
    [HttpGet]
    [Authorize(Roles = AppRoles.Admin)]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<OrderResponseDto>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    public ActionResult<ApiResponse<IReadOnlyList<OrderResponseDto>>> GetAll()
    {
        var items = orderService.GetAll();
        return Ok(ApiResponse<IReadOnlyList<OrderResponseDto>>.Ok(items, localization.GetMessage("common.found")));
    }

    /// <summary>Get orders for the currently authenticated user.</summary>
    [HttpGet("my")]
    [Authorize]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<OrderResponseDto>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    public ActionResult<ApiResponse<IReadOnlyList<OrderResponseDto>>> GetMyOrders()
    {
        var userId = TryGetCurrentUserId() ?? throw new UnauthorizedAccessException();
        var items = orderService.GetByUser(userId);
        return Ok(ApiResponse<IReadOnlyList<OrderResponseDto>>.Ok(items, localization.GetMessage("common.found")));
    }

    /// <summary>Get an order by ID (Owner or Admin).</summary>
    [HttpGet("{id:decimal}")]
    [Authorize]
    [ProducesResponseType(typeof(ApiResponse<OrderResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public ActionResult<ApiResponse<OrderResponseDto>> GetById([FromRoute] decimal id)
    {
        var order = orderService.GetById(id);

        if (!User.IsInRole(AppRoles.Admin))
        {
            var currentUserId = TryGetCurrentUserId();
            if (currentUserId is null || order.UserId != currentUserId)
                return Forbid();
        }

        return Ok(ApiResponse<OrderResponseDto>.Ok(order, localization.GetMessage("common.found")));
    }

    /// <summary>Update order status (Admin only).</summary>
    [HttpPatch("{id:decimal}/status")]
    [Authorize(Roles = AppRoles.Admin)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public ActionResult<ApiResponse<object>> UpdateStatus([FromRoute] decimal id, [FromBody] UpdateOrderStatusDto input)
    {
        orderService.UpdateStatus(id, input);
        return Ok(ApiResponse<object>.Ok(null, localization.GetMessage("common.updated")));
    }

    private decimal? TryGetCurrentUserId()
    {
        var raw = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub");
        return decimal.TryParse(raw, out var id) ? id : null;
    }
}