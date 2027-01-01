using System;
namespace GroceryStore.Core.DTOs.OrderItem
{
    public class UpdateOrderItemDto
    {
        public int OrderItemId { get; set; }

        public decimal Quantity { get; set; }
    }
}