using System;
namespace GalaxyTraining.Core.DTOs.OrderItem
{
    public class CreateOrderItemDto
    {
        public int OrderId { get; set; }

        public int ProductId { get; set; }

        public decimal Quantity { get; set; }
    }
}