using GroceryStore.Core.DTOs;
using GroceryStore.Core.Models;
using GroceryStore.Core.Repository;
using GroceryStore.Core.Services;

namespace GroceryStore.Infra.Services;

public sealed class OrderService(IOrderRepository repository, IOrderItemRepository orderItems) : IOrderService
{
    public decimal Create(CreateOrderDto input, decimal? userId = null) =>
        repository.Create(new Order
        {
            UserId = userId,
            CustomerName = input.CustomerName,
            CustomerPhone = input.CustomerPhone,
            DeliveryAddress = input.DeliveryAddress,
            PaymentMethod = "COD",
            Orderitems = input.Items.Select(item => new Orderitem
            {
                ProductId = item.ProductId,
                Quantity = item.Quantity
            }).ToList()
        });

    public OrderResponseDto GetById(decimal orderId) =>
        ToResponse(repository.GetById(orderId) ?? throw new KeyNotFoundException());

    public IReadOnlyList<OrderResponseDto> GetByUser(decimal userId) =>
        repository.GetByUser(userId).Select(ToResponse).ToList();

    public IReadOnlyList<OrderResponseDto> GetAll() =>
        repository.GetAll().Select(ToResponse).ToList();

    public void UpdateStatus(decimal orderId, UpdateOrderStatusDto input)
    {
        if (repository.UpdateStatus(orderId, input.Status.Trim().ToUpperInvariant()) == 0)
            throw new KeyNotFoundException();
    }

    private OrderResponseDto ToResponse(Order order)
    {
        var items = orderItems.GetOrderItems(checked((int)order.OrderId))
            .Select(item => new OrderLineResponseDto(item.ProductId, item.Quantity, item.UnitPrice))
            .ToList();

        return new(order.OrderId, order.UserId, order.CustomerName, order.CustomerPhone, order.DeliveryAddress,
            order.PaymentMethod, order.Status, order.TotalAmount, order.CreatedAt, items);
    }
}
