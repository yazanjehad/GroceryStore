<<<<<<< HEAD
﻿using System;

public class Class1
{
	public Class1()
	{
	}
}
=======
﻿using GalaxyTraining.Core.Models;
using System.Collections.Generic;

namespace GalaxyTraining.Core.Repository
{
    public interface IOrderItemRepository
    {
        List<OrderItem> GetOrderItems(int orderId);

        int CreateOrderItem(int orderId, int productId, decimal quantity);

        int UpdateOrderItem(int orderItemId, decimal quantity);

        int DeleteOrderItem(int orderItemId);
    }
}
>>>>>>> origin/feature/repo-category
