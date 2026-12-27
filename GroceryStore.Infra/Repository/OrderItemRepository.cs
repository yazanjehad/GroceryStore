using System.Data;
using Dapper;
using GroceryStore.Core.Common;
using GroceryStore.Core.Models;
using GroceryStore.Core.Repository;
using Oracle.ManagedDataAccess.Client;

namespace GroceryStore.Infra.Repository;

public sealed class OrderItemRepository : IOrderItemRepository
{
    private readonly IDbContext _dbContext;

    public OrderItemRepository(IDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public List<Orderitem> GetOrderItems(int orderId)
    {
        var parameters = new DynamicParameters();
        parameters.Add("p_order_id", orderId, DbType.Int32);
        parameters.Add("p_cursor", new RefCursorParameter());

        using var connection = _dbContext.GetConnection;
        var rows = connection.Query(
            "PKG_ORDERS.SP_ORDER_GET_ITEMS",
            parameters,
            commandType: CommandType.StoredProcedure);

        return rows.Cast<IDictionary<string, object?>>()
            .Select(row => new Orderitem
            {
                OrderItemId = Convert.ToInt32(row["ORDER_ITEM_ID"]),
                OrderId = Convert.ToInt32(row["ORDER_ID"]),
                ProductId = Convert.ToInt32(row["PRODUCT_ID"]),
                Quantity = Convert.ToDecimal(row["QUANTITY"]),
                UnitPrice = row.TryGetValue("UNIT_PRICE", out var unitPrice) && unitPrice is not null
                    ? Convert.ToDecimal(unitPrice)
                    : 0m
            })
            .ToList();
    }

    public int CreateOrderItem(int orderId, int productId, decimal quantity)
    {
        using var connection = _dbContext.GetConnection;
        using var transaction = connection.BeginTransaction();

        var parameters = new DynamicParameters();
        parameters.Add("p_order_id", orderId, DbType.Int32);
        parameters.Add("p_product_id", productId, DbType.Int32);
        parameters.Add("p_quantity", quantity, DbType.Decimal);

        connection.Execute(
            "PKG_ORDERS.SP_ORDER_ADD_ITEM_AND_DEDUCT",
            parameters,
            transaction,
            commandType: CommandType.StoredProcedure);

        var totalParameters = new DynamicParameters();
        totalParameters.Add("p_order_id", orderId, DbType.Int32);
        totalParameters.Add("p_total", dbType: DbType.Decimal, direction: ParameterDirection.Output);

        connection.Execute(
            "PKG_ORDERS.SP_ORDER_FINALIZE_TOTAL",
            totalParameters,
            transaction,
            commandType: CommandType.StoredProcedure);

        transaction.Commit();
        return 1;
    }

    public int UpdateOrderItem(int orderItemId, decimal quantity)
    {
        var parameters = new DynamicParameters();
        parameters.Add("p_order_item_id", orderItemId, DbType.Int32);
        parameters.Add("p_quantity", quantity, DbType.Decimal);
        parameters.Add("p_rows", dbType: DbType.Int32, direction: ParameterDirection.Output);

        using var connection = _dbContext.GetConnection;
        using var transaction = connection.BeginTransaction();

        connection.Execute(
            "PKG_ORDERS.SP_ORDERITEM_UPDATE",
            parameters,
            transaction,
            commandType: CommandType.StoredProcedure);

        var affectedRows = parameters.Get<int>("p_rows");
        transaction.Commit();
        return affectedRows;
    }

    public int DeleteOrderItem(int orderItemId)
    {
        var parameters = new DynamicParameters();
        parameters.Add("p_order_item_id", orderItemId, DbType.Int32);
        parameters.Add("p_rows", dbType: DbType.Int32, direction: ParameterDirection.Output);

        using var connection = _dbContext.GetConnection;
        using var transaction = connection.BeginTransaction();

        connection.Execute(
            "PKG_ORDERS.SP_ORDERITEM_DELETE",
            parameters,
            transaction,
            commandType: CommandType.StoredProcedure);

        var affectedRows = parameters.Get<int>("p_rows");
        transaction.Commit();
        return affectedRows;
    }

    private sealed class RefCursorParameter : SqlMapper.ICustomQueryParameter
    {
        public void AddParameter(IDbCommand command, string name)
        {
            command.Parameters.Add(new OracleParameter(name, OracleDbType.RefCursor)
            {
                Direction = ParameterDirection.Output
            });
        }
    }
}