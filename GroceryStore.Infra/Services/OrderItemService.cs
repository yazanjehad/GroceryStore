using FluentValidation;
using GroceryStore.Core.DTOs.OrderItem;
using GroceryStore.Core.Models;
using GroceryStore.Core.Repository;
using GroceryStore.Core.Services;

namespace GroceryStore.Infra.Services;

public sealed class OrderItemService(
    IOrderItemRepository orderItemRepository,
    IOrderRepository orderRepository,
    IValidator<CreateOrderItemDto> createValidator,
    IValidator<UpdateOrderItemDto> updateValidator) : IOrderItemService
{
    private void EnsureOrderIsEditable(int orderId)
    {
        var order = orderRepository.GetById(orderId)
      ?? throw new KeyNotFoundException("common.not_found");

        if (order.Status is "CANCELLED" or "DELIVERED")
            throw new InvalidOperationException("orders.cannot_modify");
    }

    public IReadOnlyList<OrderItemResponseDto> GetByOrderId(int orderId)
    {
        if (orderId <= 0)
            throw new ArgumentOutOfRangeException(nameof(orderId), "validation.order_id_invalid");

        return orderItemRepository.GetOrderItems(orderId)
            .Select(ToDto)
            .ToList();
    }

    public OrderItemResponseDto GetById(int orderItemId)
    {
        if (orderItemId <= 0)
            throw new ArgumentOutOfRangeException(nameof(orderItemId), "validation.order_item_id_invalid");

        var item = orderItemRepository.GetOrderItemById(orderItemId)
            ?? throw new KeyNotFoundException("common.not_found");

        return ToDto(item);
    }

    public int Create(CreateOrderItemDto dto)
    {
        createValidator.ValidateAndThrow(dto);
        EnsureOrderIsEditable(dto.OrderId);
        return orderItemRepository.CreateOrderItem(dto.OrderId, dto.ProductId, dto.Quantity);
    }

    public int Update(UpdateOrderItemDto dto)
    {
        updateValidator.ValidateAndThrow(dto);

        var existingItem = orderItemRepository.GetOrderItemById(dto.OrderItemId)
            ?? throw new KeyNotFoundException("common.not_found");

        EnsureOrderIsEditable((int)existingItem.OrderId);

        var result = orderItemRepository.UpdateOrderItem(dto.OrderItemId, dto.Quantity);
        if (result == 0)
            throw new KeyNotFoundException("common.not_found");

        return result;
    }

    public int Delete(int orderItemId)
    {
        if (orderItemId <= 0)
            throw new ArgumentOutOfRangeException(nameof(orderItemId), "validation.order_item_id_invalid");

        var existingItem = orderItemRepository.GetOrderItemById(orderItemId)
            ?? throw new KeyNotFoundException("common.not_found");

        EnsureOrderIsEditable((int)existingItem.OrderId);

        var result = orderItemRepository.DeleteOrderItem(orderItemId);
        if (result == 0)
            throw new KeyNotFoundException("common.not_found");

        return result;
    }

    private static OrderItemResponseDto ToDto(Orderitem x) => new(
        OrderItemId: (int)x.OrderItemId,
        OrderId: (int)x.OrderId,
        ProductId: (int)x.ProductId,
        ProductName: x.ProductName,
        Quantity: x.Quantity,
        UnitPrice: x.UnitPrice,
        SubTotal: x.Quantity * x.UnitPrice);
}