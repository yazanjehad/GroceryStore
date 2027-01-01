namespace GroceryStore.Core.DTOs.Order;

public sealed record CreateOrderItemInput(decimal ProductId, decimal Quantity);

public sealed record CreateOrderDto(
    string CustomerName,
    string CustomerPhone,
    string DeliveryAddress,
    IReadOnlyList<CreateOrderItemInput> Items);

public sealed record UpdateOrderStatusDto(string Status);

public sealed record OrderLineResponseDto(decimal ProductId, decimal Quantity, decimal UnitPrice);

public sealed record OrderResponseDto(
    decimal OrderId,
    decimal? UserId,
    string CustomerName,
    string CustomerPhone,
    string DeliveryAddress,
    string PaymentMethod,
    string Status,
    decimal TotalAmount,
    DateTime CreatedAt,
    IReadOnlyList<OrderLineResponseDto> Items);