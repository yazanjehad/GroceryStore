using System.Data;
using Dapper;
using GroceryStore.Core.Common;
using GroceryStore.Core.Models;
using GroceryStore.Core.Repository;
using Oracle.ManagedDataAccess.Client;

namespace GroceryStore.Infra.Repository;

public sealed class InventoryBatchRepository(IDbContext dbContext) : IInventoryBatchRepository
{
    public IReadOnlyList<Inventorybatch> GetByProduct(decimal productId)
    {
        var parameters = new DynamicParameters();
        parameters.Add("p_product_id", productId, DbType.Decimal);
        parameters.Add("p_cursor", new RefCursorParameter());

        using var connection = OpenConnection();
        var rows = connection.Query("PKG_INVENTORY.SP_BATCH_GET_BY_PRODUCT", parameters,
            commandType: CommandType.StoredProcedure);

        return rows.Cast<IDictionary<string, object?>>()
            .Select(row => new Inventorybatch
            {
                BatchId = Convert.ToDecimal(row["BATCH_ID"]),
                ProductId = Convert.ToDecimal(row["PRODUCT_ID"]),
                BatchCode = Convert.ToString(row["BATCH_CODE"]) ?? string.Empty,
                Quantity = row["QUANTITY"] is { } qty and not DBNull ? Convert.ToDecimal(qty) : 0m,
                ExpiryDate = row["EXPIRY_DATE"] is { } exp and not DBNull ? Convert.ToDateTime(exp) : null,
                ReceivedAt = row["RECEIVED_AT"] is { } rec and not DBNull ? Convert.ToDateTime(rec) : DateTime.MinValue
            })
            .ToList();
    }

    public Inventorybatch? GetById(decimal batchId)
    {
        const string sql = """
            SELECT BATCH_ID AS BatchId, PRODUCT_ID AS ProductId, BATCH_CODE AS BatchCode,
                   QUANTITY AS Quantity, EXPIRY_DATE AS ExpiryDate, RECEIVED_AT AS ReceivedAt
            FROM INVENTORYBATCH WHERE BATCH_ID = :batchId
            """;

        using var connection = OpenConnection();
        return connection.QuerySingleOrDefault<Inventorybatch>(sql, new { batchId });
    }

    public decimal Create(Inventorybatch batch)
    {
        var parameters = new DynamicParameters();
        parameters.Add("p_product_id", batch.ProductId, DbType.Decimal);
        parameters.Add("p_batch_code", batch.BatchCode, DbType.String);
        parameters.Add("p_quantity", batch.Quantity, DbType.Decimal);
        parameters.Add("p_expiry_date", batch.ExpiryDate, DbType.Date);
        parameters.Add("p_batch_id", dbType: DbType.Decimal, direction: ParameterDirection.Output);

        using var connection = OpenConnection();
        using var transaction = connection.BeginTransaction();

        try
        {
            connection.Execute("PKG_INVENTORY.SP_BATCH_ADD", parameters, transaction,
                commandType: CommandType.StoredProcedure);
            var batchId = parameters.Get<decimal>("p_batch_id");
            transaction.Commit();
            return batchId;
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    public int Update(Inventorybatch batch)
    {
        var parameters = new DynamicParameters();
        parameters.Add("p_batch_id", batch.BatchId, DbType.Decimal);
        parameters.Add("p_quantity", batch.Quantity, DbType.Decimal);
        parameters.Add("p_expiry_date", batch.ExpiryDate, DbType.Date);

        return ExecuteChange("PKG_INVENTORY.SP_BATCH_UPDATE", parameters);
    }

    public int Delete(decimal batchId)
    {
        var parameters = new DynamicParameters();
        parameters.Add("p_batch_id", batchId, DbType.Decimal);

        return ExecuteChange("PKG_INVENTORY.SP_BATCH_DELETE", parameters);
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