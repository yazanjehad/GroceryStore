using System.Data;
using Dapper;
using GroceryStore.Core.Common;
using GroceryStore.Core.Models;
using GroceryStore.Core.Repository;
using Oracle.ManagedDataAccess.Client;

namespace GroceryStore.Infra.Repository;

public sealed class CategoryRepository(IDbContext dbContext) : ICategoryRepository
{
    public IReadOnlyList<Category> GetAll()
    {
        var parameters = new DynamicParameters();
        parameters.Add("p_cursor", new RefCursorParameter());

        using var connection = OpenConnection();
        var rows = connection.Query(
            "PKG_CATALOG.SP_CATEGORY_GET_ALL",
            parameters,
            commandType: CommandType.StoredProcedure);

        return rows.Cast<IDictionary<string, object?>>()
            .Select(MapCategory)
            .ToList();
    }

    public Category? GetById(int categoryId) =>
        GetAll().FirstOrDefault(c => c.CategoryId == categoryId);

    public int Create(string name, string? description)
    {
        var parameters = new DynamicParameters();
        parameters.Add("p_name", name, DbType.String);
        parameters.Add("p_description", description, DbType.String);
        parameters.Add("p_category_id", dbType: DbType.Int32, direction: ParameterDirection.Output);

        using var connection = OpenConnection();
        using var transaction = connection.BeginTransaction();

        connection.Execute(
            "PKG_CATALOG.SP_CATEGORY_CREATE",
            parameters,
            transaction,
            commandType: CommandType.StoredProcedure);

        var id = parameters.Get<int>("p_category_id");
        transaction.Commit();
        return id;
    }

    public int Update(int categoryId, string name, string? description)
    {
        var parameters = new DynamicParameters();
        parameters.Add("p_category_id", categoryId, DbType.Int32);
        parameters.Add("p_name", name, DbType.String);
        parameters.Add("p_description", description, DbType.String);
        parameters.Add("p_rows", dbType: DbType.Int32, direction: ParameterDirection.Output);

        using var connection = OpenConnection();
        using var transaction = connection.BeginTransaction();

        connection.Execute(
            "PKG_CATALOG.SP_CATEGORY_UPDATE",
            parameters,
            transaction,
            commandType: CommandType.StoredProcedure);

        var rows = parameters.Get<int>("p_rows");
        transaction.Commit();
        return rows;
    }

    public int Delete(int categoryId)
    {
        var parameters = new DynamicParameters();
        parameters.Add("p_category_id", categoryId, DbType.Int32);
        parameters.Add("p_rows", dbType: DbType.Int32, direction: ParameterDirection.Output);

        using var connection = OpenConnection();
        using var transaction = connection.BeginTransaction();

        connection.Execute(
            "PKG_CATALOG.SP_CATEGORY_DELETE",
            parameters,
            transaction,
            commandType: CommandType.StoredProcedure);

        var rows = parameters.Get<int>("p_rows");
        transaction.Commit();
        return rows;
    }

    private IDbConnection OpenConnection()
    {
        var connection = dbContext.GetConnection;
        if (connection.State != ConnectionState.Open)
            connection.Open();
        return connection;
    }

    private static Category MapCategory(IDictionary<string, object?> row) => new()
    {
        CategoryId = Convert.ToInt32(row["CATEGORY_ID"]),
        Name = Convert.ToString(row["NAME"]) ?? string.Empty,
        Description = row["DESCRIPTION"] is null or DBNull ? null : Convert.ToString(row["DESCRIPTION"])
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