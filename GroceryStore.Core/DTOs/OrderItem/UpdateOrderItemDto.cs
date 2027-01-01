using System;
namespace GalaxyTraining.Core.DTOs.OrderItem
{
    public class UpdateOrderItemDto
    {
        public int OrderItemId { get; set; }

        public decimal Quantity { get; set; }
    }
}