using System.Data;
using Dapper;
using GroceryStore.Core.Common;
using GroceryStore.Core.Models;
using GroceryStore.Core.Repository;
using Oracle.ManagedDataAccess.Client;

namespace GroceryStore.Infra.Repository;

public sealed class OrderRepository : IOrderRepository
{
    private readonly IDbContext _dbContext;

    public OrderRepository(IDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Order? GetById(decimal orderId)
    {
        const string sql = """
            SELECT ORDER_ID AS OrderId, USER_ID AS UserId, CUSTOMER_NAME AS CustomerName,
                   CUSTOMER_PHONE AS CustomerPhone, DELIVERY_ADDRESS AS DeliveryAddress,
                   PAYMENT_METHOD AS PaymentMethod, STATUS, TOTAL_AMOUNT AS TotalAmount, CREATED_AT AS CreatedAt
            FROM ORDERS WHERE ORDER_ID = :orderId
            """;

        using var connection = _dbContext.GetConnection;
        return connection.QuerySingleOrDefault<Order>(sql, new { orderId });
    }

    public decimal Create(Order order)
    {
        if (order.Orderitems.Count == 0)
            throw new ArgumentException("An order must contain at least one item.", nameof(order));

        var header = new DynamicParameters();
        header.Add("p_user_id", order.UserId, DbType.Decimal);
        header.Add("p_customer_name", order.CustomerName, DbType.String);
        header.Add("p_customer_phone", order.CustomerPhone, DbType.String);
        header.Add("p_delivery_address", order.DeliveryAddress, DbType.String);
        header.Add("p_payment_method", order.PaymentMethod ?? "COD", DbType.String);
        header.Add("p_order_id", dbType: DbType.Decimal, direction: ParameterDirection.Output);

        using var connection = _dbContext.GetConnection;
        using var transaction = connection.BeginTransaction();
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

    public IReadOnlyList<Order> GetByUser(decimal userId)
    {
        var parameters = new DynamicParameters();
        parameters.Add("p_user_id", userId, DbType.Decimal);

        return ReadOrders("PKG_ORDERS.SP_ORDER_GET_BY_USER", parameters);
    }

    public IReadOnlyList<Order> GetAll()
    {
        return ReadOrders("PKG_ORDERS.SP_ORDER_GET_ALL", new DynamicParameters());
    }

    public int UpdateStatus(decimal orderId, string status)
    {
        var parameters = new DynamicParameters();
        parameters.Add("p_order_id", orderId, DbType.Decimal);
        parameters.Add("p_new_status", status, DbType.String);
        parameters.Add("p_rows", dbType: DbType.Int32, direction: ParameterDirection.Output);

        using var connection = _dbContext.GetConnection;
        using var transaction = connection.BeginTransaction();
        connection.Execute("PKG_ORDERS.SP_ORDER_UPDATE_STATUS", parameters, transaction,
            commandType: CommandType.StoredProcedure);
        var affectedRows = parameters.Get<int>("p_rows");
        transaction.Commit();
        return affectedRows;
    }

    private IReadOnlyList<Order> ReadOrders(string procedure, DynamicParameters parameters)
    {
        parameters.Add("p_cursor", new RefCursorParameter());

        using var connection = _dbContext.GetConnection;
        var rows = connection.Query(procedure, parameters, commandType: CommandType.StoredProcedure);

        return rows.Cast<IDictionary<string, object?>>()
            .Select(row => new Order
            {
                OrderId = Convert.ToDecimal(row["ORDER_ID"]),
                UserId = row["USER_ID"] is { } userId ? Convert.ToDecimal(userId) : null,
                CustomerName = (string)row["CUSTOMER_NAME"]!,
                CustomerPhone = (string)row["CUSTOMER_PHONE"]!,
                DeliveryAddress = (string)row["DELIVERY_ADDRESS"]!,
                PaymentMethod = (string)row["PAYMENT_METHOD"]!,
                Status = (string)row["STATUS"]!,
                TotalAmount = Convert.ToDecimal(row["TOTAL_AMOUNT"]),
                CreatedAt = (DateTime)row["CREATED_AT"]!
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
