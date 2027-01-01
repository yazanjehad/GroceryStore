using System;
using GalaxyTraining.Core.DTOs.OrderItem;
using System.Collections.Generic;

namespace GalaxyTraining.Core.Services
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