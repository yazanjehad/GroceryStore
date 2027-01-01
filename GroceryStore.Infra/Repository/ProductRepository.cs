using System.Data;
using Dapper;
using GroceryStore.Core.Common;
using GroceryStore.Core.Models;
using GroceryStore.Core.Repository;
using Oracle.ManagedDataAccess.Client;

namespace GroceryStore.Infra.Repository;

public sealed class ProductRepository(IDbContext dbContext) : IProductRepository
{
    public IReadOnlyList<ProductCatalogEntry> GetCatalog(decimal? categoryId = null, string? search = null, bool? isActive = true)
    {
        var parameters = new DynamicParameters();
        parameters.Add("p_category_id", categoryId, DbType.Decimal);
        parameters.Add("p_search", search, DbType.String);
        parameters.Add("p_cursor", new RefCursorParameter());
        parameters.Add("p_is_active", isActive.HasValue ? (isActive.Value ? 1 : 0) : (int?)null, DbType.Int32);

        using var connection = OpenConnection();
        return connection.Query("PKG_CATALOG.SP_PRODUCT_GET_CATALOG", parameters,
                commandType: CommandType.StoredProcedure)
            .Cast<IDictionary<string, object?>>()
            .Select(MapCatalogEntry)
            .ToList();
    }

    public ProductCatalogEntry? GetById(decimal productId)
    {
        var parameters = new DynamicParameters();
        parameters.Add("p_product_id", productId, DbType.Decimal);
        parameters.Add("p_cursor", new RefCursorParameter());

        using var connection = OpenConnection();
        var row = (IDictionary<string, object?>?)connection.QuerySingleOrDefault(
            "PKG_CATALOG.SP_PRODUCT_GET_BY_ID", parameters, commandType: CommandType.StoredProcedure);
        return row is null ? null : MapCatalogEntry(row);
    }

    public decimal Create(Product product)
    {
        var parameters = new DynamicParameters();
        AddProductFields(parameters, product);
        parameters.Add("p_product_id", dbType: DbType.Decimal, direction: ParameterDirection.Output);

        using var connection = OpenConnection();
        using var transaction = connection.BeginTransaction();

        try
        {
            connection.Execute("PKG_CATALOG.SP_PRODUCT_CREATE", parameters, transaction,
                commandType: CommandType.StoredProcedure);
            var productId = parameters.Get<decimal>("p_product_id");
            transaction.Commit();
            return productId;
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    public int Update(Product product)
    {
        var isActive = product.IsActive
            ?? throw new ArgumentException("Product active status is required for updates.", nameof(product));

        var parameters = new DynamicParameters();
        parameters.Add("p_product_id", product.ProductId, DbType.Decimal);
        AddProductFields(parameters, product);
        parameters.Add("p_is_active", isActive ? 1 : 0, DbType.Int32);
        parameters.Add("p_rows", dbType: DbType.Int32, direction: ParameterDirection.Output);

        using var connection = OpenConnection();
        using var transaction = connection.BeginTransaction();

        try
        {
            connection.Execute("PKG_CATALOG.SP_PRODUCT_UPDATE", parameters, transaction,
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

    private static void AddProductFields(DynamicParameters parameters, Product product)
    {
        parameters.Add("p_category_id", product.CategoryId, DbType.Decimal);
        parameters.Add("p_unit_id", product.UnitId, DbType.Decimal);
        parameters.Add("p_name", product.Name, DbType.String);
        parameters.Add("p_description", product.Description, DbType.String);
        parameters.Add("p_price", product.Price, DbType.Decimal);
        parameters.Add("p_image_url", product.ImageUrl, DbType.String);
    }

    private static ProductCatalogEntry MapCatalogEntry(IDictionary<string, object?> row)
    {
        var isActiveRaw = row["IS_ACTIVE"];
        var isActive = isActiveRaw is bool b
            ? b
            : isActiveRaw is { } and not DBNull && Convert.ToInt32(isActiveRaw) != 0;

        return new ProductCatalogEntry(
            Convert.ToDecimal(row["PRODUCT_ID"]),
            Convert.ToDecimal(row["CATEGORY_ID"]),
            Convert.ToString(row["CATEGORY_NAME"]) ?? string.Empty,
            Convert.ToDecimal(row["UNIT_ID"]),
            Convert.ToString(row["UNIT_NAME"]) ?? string.Empty,
            Convert.ToString(row["NAME"]) ?? string.Empty,
            row["DESCRIPTION"] is { } desc and not DBNull ? Convert.ToString(desc) : null,
            row["PRICE"] is { } price and not DBNull ? Convert.ToDecimal(price) : 0m,
            row["IMAGE_URL"] is { } img and not DBNull ? Convert.ToString(img) : null,
            isActive,
            row["AVAILABLE_QTY"] is { } qty and not DBNull ? Convert.ToDecimal(qty) : 0m,
            row["NEAREST_EXPIRY_DATE"] is { } exp and not DBNull ? Convert.ToDateTime(exp) : null);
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