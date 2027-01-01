using System;
using System.Collections.Generic;
using GroceryStore.Core.DTOs.OrderItem;

namespace GroceryStore.Core.Services
{
    public interface IOrderItemService
    {
        List<OrderItemResponseDto> GetByOrderId(int orderId);

        OrderItemResponseDto GetById(int orderItemId);

        int Create(CreateOrderItemDto dto);

        int Update(UpdateOrderItemDto dto);

        int Delete(int orderItemId);
    }
}