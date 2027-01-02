using System.Data;
using Dapper;
using GroceryStore.Core.Common;
using GroceryStore.Core.Models;
using GroceryStore.Core.Repository;
using Oracle.ManagedDataAccess.Client;

namespace GroceryStore.Infra.Repository;

public sealed class OrderItemRepository(IDbContext dbContext) : IOrderItemRepository
{
    public IReadOnlyList<Orderitem> GetOrderItems(int orderId)
    {
        var parameters = new DynamicParameters();
        parameters.Add("p_order_id", orderId, DbType.Int32);
        parameters.Add("p_cursor", new RefCursorParameter());

        using var connection = OpenConnection();
        var rows = connection.Query(
            "PKG_ORDERS.SP_ORDER_GET_ITEMS",
            parameters,
            commandType: CommandType.StoredProcedure);

        return rows.Cast<IDictionary<string, object?>>()
            .Select(MapOrderItem)
            .ToList();
    }

    public Orderitem? GetOrderItemById(int orderItemId)
    {
        using var connection = OpenConnection();
        var row = connection.QuerySingleOrDefault(
            """
            SELECT oi.ORDER_ITEM_ID, oi.ORDER_ID, oi.PRODUCT_ID, p.NAME AS PRODUCT_NAME, oi.QUANTITY, oi.UNIT_PRICE
            FROM ORDERITEM oi
            JOIN PRODUCT p ON p.PRODUCT_ID = oi.PRODUCT_ID
            WHERE oi.ORDER_ITEM_ID = :orderItemId
            """,
            new { orderItemId });

        return row is IDictionary<string, object?> dict ? MapOrderItem(dict) : null;
    }

    public int CreateOrderItem(int orderId, int productId, decimal quantity)
    {
        using var connection = OpenConnection();
        using var transaction = connection.BeginTransaction();

        try
        {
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
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    public int UpdateOrderItem(int orderItemId, decimal quantity)
    {
        var parameters = new DynamicParameters();
        parameters.Add("p_order_item_id", orderItemId, DbType.Int32);
        parameters.Add("p_quantity", quantity, DbType.Decimal);

        return ExecuteChange("PKG_ORDERS.SP_ORDERITEM_UPDATE", parameters);
    }

    public int DeleteOrderItem(int orderItemId)
    {
        var parameters = new DynamicParameters();
        parameters.Add("p_order_item_id", orderItemId, DbType.Int32);

        return ExecuteChange("PKG_ORDERS.SP_ORDERITEM_DELETE", parameters);
    }

    private int ExecuteChange(string procedure, DynamicParameters parameters)
    {
        parameters.Add("p_rows", dbType: DbType.Int32, direction: ParameterDirection.Output);

        using var connection = OpenConnection();
        using var transaction = connection.BeginTransaction();

        try
        {
            connection.Execute(procedure, parameters, transaction, commandType: CommandType.StoredProcedure);
            var affectedRows = parameters.Get<int>("p_rows");
            transaction.Commit();
            return affectedRows;
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    private IDbConnection OpenConnection()
    {
        var connection = dbContext.GetConnection;
        if (connection.State != ConnectionState.Open)
            connection.Open();
        return connection;
    }

    private static Orderitem MapOrderItem(IDictionary<string, object?> row) => new()
    {
        OrderItemId = Convert.ToInt32(row["ORDER_ITEM_ID"]),
        OrderId = Convert.ToInt32(row["ORDER_ID"]),
        ProductId = Convert.ToInt32(row["PRODUCT_ID"]),
        ProductName = row.TryGetValue("PRODUCT_NAME", out var name) && name is not null and not DBNull
            ? Convert.ToString(name) ?? string.Empty
            : string.Empty,
        Quantity = Convert.ToDecimal(row["QUANTITY"]),
        UnitPrice = row.TryGetValue("UNIT_PRICE", out var unitPrice) && unitPrice is not null and not DBNull
            ? Convert.ToDecimal(unitPrice)
            : 0m
    };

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