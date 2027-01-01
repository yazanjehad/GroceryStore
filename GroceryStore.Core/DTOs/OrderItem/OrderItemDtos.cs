namespace GroceryStore.Core.DTOs.OrderItem;

public sealed record CreateOrderItemDto(int OrderId, int ProductId, decimal Quantity);
public sealed record UpdateOrderItemDto(int OrderItemId, decimal Quantity);
public sealed record OrderItemResponseDto(
    int OrderItemId,
    int OrderId,
    int ProductId,
    string ProductName,
    decimal Quantity,
    decimal UnitPrice,
    decimal SubTotal);