using GroceryStore.Core.Models;

namespace GroceryStore.Core.Repository;

public interface IOrderItemRepository
{
    IReadOnlyList<Orderitem> GetOrderItems(int orderId);
    Orderitem? GetOrderItemById(int orderItemId);
    int CreateOrderItem(int orderId, int productId, decimal quantity);
    int UpdateOrderItem(int orderItemId, decimal quantity);
    int DeleteOrderItem(int orderItemId);
}