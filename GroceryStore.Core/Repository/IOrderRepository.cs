using GroceryStore.Core.Models;

namespace GroceryStore.Core.Repository;

public interface IOrderRepository
{
    Order? GetById(decimal orderId);
    decimal Create(Order order);
    IReadOnlyList<Order> GetByUser(decimal userId);
    IReadOnlyList<Order> GetAll();
    int UpdateStatus(decimal orderId, string status);
}
