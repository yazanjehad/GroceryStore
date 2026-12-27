using System.Collections.Generic;
using GroceryStore.Core.Models;

namespace GroceryStore.Core.Repository;

public interface IOrderItemRepository
{
    List<Orderitem> GetOrderItems(int orderId);

    int CreateOrderItem(int orderId, int productId, decimal quantity);

    int UpdateOrderItem(int orderItemId, decimal quantity);

    int DeleteOrderItem(int orderItemId);
}