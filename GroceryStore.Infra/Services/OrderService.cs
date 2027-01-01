using FluentValidation;
using GroceryStore.Core.DTOs.Order;
using GroceryStore.Core.Models;
using GroceryStore.Core.Repository;
using GroceryStore.Core.Services;

namespace GroceryStore.Infra.Services;

public sealed class OrderService(
    IOrderRepository repository,
    IOrderItemRepository orderItems,
    IValidator<CreateOrderDto> createValidator,
    IValidator<UpdateOrderStatusDto> updateStatusValidator) : IOrderService
{
    public decimal Create(CreateOrderDto input, decimal? userId = null)
    {
        createValidator.ValidateAndThrow(input);

        var order = new Order
        {
            UserId = userId,
            CustomerName = input.CustomerName.Trim(),
            CustomerPhone = input.CustomerPhone.Trim(),
            DeliveryAddress = input.DeliveryAddress.Trim(),
            PaymentMethod = "COD",
            Orderitems = input.Items.Select(item => new Orderitem
            {
                ProductId = item.ProductId,
                Quantity = item.Quantity
            }).ToList()
        };

        return repository.Create(order);
    }

    public OrderResponseDto GetById(decimal orderId)
    {
        if (orderId <= 0)
            throw new ArgumentOutOfRangeException(nameof(orderId), "validation.order_id_invalid");

        var order = repository.GetById(orderId)
            ?? throw new KeyNotFoundException("common.not_found");

        return ToResponse(order);
    }

    public IReadOnlyList<OrderResponseDto> GetByUser(decimal userId)
    {
        if (userId <= 0)
            throw new ArgumentOutOfRangeException(nameof(userId), "common.validation_failed");

        return repository.GetByUser(userId).Select(ToResponse).ToList();
    }

    public IReadOnlyList<OrderResponseDto> GetAll() =>
        repository.GetAll().Select(ToResponse).ToList();

    public void UpdateStatus(decimal orderId, UpdateOrderStatusDto input)
    {
        if (orderId <= 0)
            throw new ArgumentOutOfRangeException(nameof(orderId), "validation.order_id_invalid");

        updateStatusValidator.ValidateAndThrow(input);

        var normalizedStatus = input.Status.Trim().ToUpperInvariant();
        if (repository.UpdateStatus(orderId, normalizedStatus) == 0)
            throw new KeyNotFoundException("common.not_found");
    }

    private OrderResponseDto ToResponse(Order order)
    {
        var items = orderItems.GetOrderItems(checked((int)order.OrderId))
            .Select(item => new OrderLineResponseDto(item.ProductId, item.Quantity, item.UnitPrice))
            .ToList();

        return new(
            order.OrderId,
            order.UserId,
            order.CustomerName,
            order.CustomerPhone,
            order.DeliveryAddress,
            order.PaymentMethod,
            order.Status,
            order.TotalAmount,
            order.CreatedAt,
            items);
    }
}