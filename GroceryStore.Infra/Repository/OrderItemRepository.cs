<<<<<<< HEAD
﻿using System;

public class Class1
{
	public Class1()
	{
	}
}
=======
﻿using Dapper;
using GalaxyTraining.Core.Models;
using GalaxyTraining.Core.Repository;
using GalaxyTraining.Infra.Common;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace GalaxyTraining.Infra.Repository
{
    public class OrderItemRepository : IOrderItemRepository
    {
        private readonly IDbContext dbContext;

        public OrderItemRepository(IDbContext _dbContext)
        {
            dbContext = _dbContext;
        }

        // GET ORDER ITEMS
        public List<OrderItem> GetOrderItems(int orderId)
        {
            var parameters = new DynamicParameters();

            parameters.Add("p_order_id", orderId, DbType.Int32);

            return dbContext.Connection
                .Query<OrderItem>(
                    "PKG_ORDERS.SP_ORDER_GET_ITEMS",
                    parameters,
                    commandType: CommandType.StoredProcedure
                ).ToList();
        }

        // CREATE ORDER ITEM
        public int CreateOrderItem(
            int orderId,
            int productId,
            decimal quantity)
        {
            var parameters = new DynamicParameters();

            parameters.Add("p_order_id", orderId, DbType.Int32);
            parameters.Add("p_product_id", productId, DbType.Int32);
            parameters.Add("p_quantity", quantity, DbType.Decimal);

            dbContext.Connection.Execute(
                "PKG_ORDERS.SP_ORDER_ADD_ITEM_AND_DEDUCT",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            // Recalculate order total
            var totalParameters = new DynamicParameters();

            totalParameters.Add("p_order_id", orderId, DbType.Int32);

            totalParameters.Add(
                "p_total",
                dbType: DbType.Decimal,
                direction: ParameterDirection.Output
            );

            dbContext.Connection.Execute(
                "PKG_ORDERS.SP_ORDER_FINALIZE_TOTAL",
                totalParameters,
                commandType: CommandType.StoredProcedure
            );

            return 1;
        }

        // UPDATE ORDER ITEM
        public int UpdateOrderItem(
            int orderItemId,
            decimal quantity)
        {
            var parameters = new DynamicParameters();

            parameters.Add(
                "p_order_item_id",
                orderItemId,
                DbType.Int32
            );

            parameters.Add("p_quantity", quantity, DbType.Decimal);

            parameters.Add(
                "p_rows",
                dbType: DbType.Int32,
                direction: ParameterDirection.Output
            );

            dbContext.Connection.Execute(
                "PKG_ORDERS.SP_ORDERITEM_UPDATE",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            return parameters.Get<int>("p_rows");
        }

        // DELETE ORDER ITEM
        public int DeleteOrderItem(int orderItemId)
        {
            var parameters = new DynamicParameters();

            parameters.Add(
                "p_order_item_id",
                orderItemId,
                DbType.Int32
            );

            parameters.Add(
                "p_rows",
                dbType: DbType.Int32,
                direction: ParameterDirection.Output
            );

            dbContext.Connection.Execute(
                "PKG_ORDERS.SP_ORDERITEM_DELETE",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            return parameters.Get<int>("p_rows");
        }
    }
}
>>>>>>> origin/feature/repo-category
