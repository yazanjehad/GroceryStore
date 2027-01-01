using GroceryStore.Core.DTOs.OrderItem;

namespace GroceryStore.Core.Services;

public interface IOrderItemService
{
    IReadOnlyList<OrderItemResponseDto> GetByOrderId(int orderId);
    OrderItemResponseDto GetById(int orderItemId);
    int Create(CreateOrderItemDto dto);
    int Update(UpdateOrderItemDto dto);
    int Delete(int orderItemId);
}