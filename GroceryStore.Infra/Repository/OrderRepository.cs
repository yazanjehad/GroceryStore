using System.Data;
using Dapper;
using GroceryStore.Core.Common;
using GroceryStore.Core.Models;
using GroceryStore.Core.Repository;
using Oracle.ManagedDataAccess.Client;

namespace GroceryStore.Infra.Repository;

public sealed class OrderRepository(IDbContext dbContext) : IOrderRepository
{
    public Order? GetById(decimal orderId)
    {
        const string sql = """
            SELECT ORDER_ID AS OrderId, USER_ID AS UserId, CUSTOMER_NAME AS CustomerName,
                   CUSTOMER_PHONE AS CustomerPhone, DELIVERY_ADDRESS AS DeliveryAddress,
                   PAYMENT_METHOD AS PaymentMethod, STATUS, TOTAL_AMOUNT AS TotalAmount, CREATED_AT AS CreatedAt
            FROM ORDERS WHERE ORDER_ID = :orderId
            """;

        using var connection = OpenConnection();
        return connection.QuerySingleOrDefault<Order>(sql, new { orderId });
    }

    public decimal Create(Order order)
    {
        if (order.Orderitems.Count == 0)
            throw new ArgumentException("An order must contain at least one item.", nameof(order));

        using var connection = OpenConnection();
        using var transaction = connection.BeginTransaction();

        try
        {
            var header = new DynamicParameters();
            header.Add("p_user_id", order.UserId, DbType.Decimal);
            header.Add("p_customer_name", order.CustomerName, DbType.String);
            header.Add("p_customer_phone", order.CustomerPhone, DbType.String);
            header.Add("p_delivery_address", order.DeliveryAddress, DbType.String);
            header.Add("p_payment_method", order.PaymentMethod ?? "COD", DbType.String);
            header.Add("p_order_id", dbType: DbType.Decimal, direction: ParameterDirection.Output);

            connection.Execute("PKG_ORDERS.SP_ORDER_CREATE_HEADER", header, transaction,
                commandType: CommandType.StoredProcedure);
            var orderId = header.Get<decimal>("p_order_id");

            // Lock stock in the same product order across concurrent checkouts.
            foreach (var item in order.Orderitems.OrderBy(item => item.ProductId))
            {
                var line = new DynamicParameters();
                line.Add("p_order_id", orderId, DbType.Decimal);
                line.Add("p_product_id", item.ProductId, DbType.Decimal);
                line.Add("p_quantity", item.Quantity, DbType.Decimal);
                connection.Execute("PKG_ORDERS.SP_ORDER_ADD_ITEM_AND_DEDUCT", line, transaction,
                    commandType: CommandType.StoredProcedure);
            }

            var total = new DynamicParameters();
            total.Add("p_order_id", orderId, DbType.Decimal);
            total.Add("p_total", dbType: DbType.Decimal, direction: ParameterDirection.Output);
            connection.Execute("PKG_ORDERS.SP_ORDER_FINALIZE_TOTAL", total, transaction,
                commandType: CommandType.StoredProcedure);

            transaction.Commit();
            return orderId;
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    public IReadOnlyList<Order> GetByUser(decimal userId)
    {
        var parameters = new DynamicParameters();
        parameters.Add("p_user_id", userId, DbType.Decimal);

        return ReadOrders("PKG_ORDERS.SP_ORDER_GET_BY_USER", parameters);
    }

    public IReadOnlyList<Order> GetAll() =>
        ReadOrders("PKG_ORDERS.SP_ORDER_GET_ALL", new DynamicParameters());

    public int UpdateStatus(decimal orderId, string status)
    {
        var parameters = new DynamicParameters();
        parameters.Add("p_order_id", orderId, DbType.Decimal);
        parameters.Add("p_new_status", status, DbType.String);
        parameters.Add("p_rows", dbType: DbType.Int32, direction: ParameterDirection.Output);

        using var connection = OpenConnection();
        using var transaction = connection.BeginTransaction();

        try
        {
            connection.Execute("PKG_ORDERS.SP_ORDER_UPDATE_STATUS", parameters, transaction,
                commandType: CommandType.StoredProcedure);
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

    private IReadOnlyList<Order> ReadOrders(string procedure, DynamicParameters parameters)
    {
        parameters.Add("p_cursor", new RefCursorParameter());

        using var connection = OpenConnection();
        var rows = connection.Query(procedure, parameters, commandType: CommandType.StoredProcedure);

        return rows.Cast<IDictionary<string, object?>>()
            .Select(row => new Order
            {
                OrderId = Convert.ToDecimal(row["ORDER_ID"]),
                UserId = row["USER_ID"] is { } userId and not DBNull ? Convert.ToDecimal(userId) : null,
                CustomerName = Convert.ToString(row["CUSTOMER_NAME"]) ?? string.Empty,
                CustomerPhone = Convert.ToString(row["CUSTOMER_PHONE"]) ?? string.Empty,
                DeliveryAddress = Convert.ToString(row["DELIVERY_ADDRESS"]) ?? string.Empty,
                PaymentMethod = Convert.ToString(row["PAYMENT_METHOD"]) ?? "COD",
                Status = Convert.ToString(row["STATUS"]) ?? string.Empty,
                TotalAmount = row["TOTAL_AMOUNT"] is { } total and not DBNull ? Convert.ToDecimal(total) : 0m,
                CreatedAt = row["CREATED_AT"] is { } created and not DBNull ? Convert.ToDateTime(created) : DateTime.MinValue
            })
            .ToList();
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