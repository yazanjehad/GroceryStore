using System.Data;
using Dapper;
using GroceryStore.Core.Common;
using GroceryStore.Core.Models;
using GroceryStore.Core.Repository;
using Oracle.ManagedDataAccess.Client;

namespace GroceryStore.Infra.Repository;

public sealed class CategoryRepository : ICategoryRepository
{
    private readonly IDbContext _dbContext;

    public CategoryRepository(IDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public List<Category> GetAllCategories()
    {
        var parameters = new DynamicParameters();
        parameters.Add("p_cursor", new RefCursorParameter());

        using var connection = _dbContext.GetConnection;
        var rows = connection.Query(
            "PKG_CATALOG.SP_CATEGORY_GET_ALL",
            parameters,
            commandType: CommandType.StoredProcedure);

        return rows.Cast<IDictionary<string, object?>>()
            .Select(row => new Category
            {
                CategoryId = Convert.ToInt32(row["CATEGORY_ID"]),
                Name = (string)row["NAME"]!,
                Description = row["DESCRIPTION"] as string
            })
            .ToList();
    }

    public int CreateCategory(Category category)
    {
        var parameters = new DynamicParameters();
        parameters.Add("p_name", category.Name, DbType.String);
        parameters.Add("p_description", category.Description, DbType.String);
        parameters.Add("p_category_id", dbType: DbType.Int32, direction: ParameterDirection.Output);

        using var connection = _dbContext.GetConnection;
        using var transaction = connection.BeginTransaction();
        connection.Execute(
            "PKG_CATALOG.SP_CATEGORY_CREATE",
            parameters,
            transaction,
            commandType: CommandType.StoredProcedure);

        var categoryId = parameters.Get<int>("p_category_id");
        transaction.Commit();
        return categoryId;
    }

    public int UpdateCategory(Category category)
    {
        var parameters = new DynamicParameters();
        parameters.Add("p_category_id", category.CategoryId, DbType.Int32);
        parameters.Add("p_name", category.Name, DbType.String);
        parameters.Add("p_description", category.Description, DbType.String);
        parameters.Add("p_rows", dbType: DbType.Int32, direction: ParameterDirection.Output);

        using var connection = _dbContext.GetConnection;
        using var transaction = connection.BeginTransaction();
        connection.Execute(
            "PKG_CATALOG.SP_CATEGORY_UPDATE",
            parameters,
            transaction,
            commandType: CommandType.StoredProcedure);

        var affectedRows = parameters.Get<int>("p_rows");
        transaction.Commit();
        return affectedRows;
    }

    public int DeleteCategory(int categoryId)
    {
        var parameters = new DynamicParameters();
        parameters.Add("p_category_id", categoryId, DbType.Int32);
        parameters.Add("p_rows", dbType: DbType.Int32, direction: ParameterDirection.Output);

        using var connection = _dbContext.GetConnection;
        using var transaction = connection.BeginTransaction();
        connection.Execute(
            "PKG_CATALOG.SP_CATEGORY_DELETE",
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