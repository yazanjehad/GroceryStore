using GroceryStore.Core.DTOs.Order;

namespace GroceryStore.Core.Services;

public interface IOrderService
{
    decimal Create(CreateOrderDto input, decimal? userId = null);
    OrderResponseDto GetById(decimal orderId);
    IReadOnlyList<OrderResponseDto> GetByUser(decimal userId);
    IReadOnlyList<OrderResponseDto> GetAll();
    void UpdateStatus(decimal orderId, UpdateOrderStatusDto input);
}