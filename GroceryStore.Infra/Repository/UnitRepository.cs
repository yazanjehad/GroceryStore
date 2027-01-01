using System.Data;
using Dapper;
using GroceryStore.Core.Common;
using GroceryStore.Core.Models;
using GroceryStore.Core.Repository;
using Oracle.ManagedDataAccess.Client;

namespace GroceryStore.Infra.Repository;

public sealed class UnitRepository(IDbContext dbContext) : IUnitRepository
{
    public IReadOnlyList<Unit> GetAll()
    {
        var parameters = new DynamicParameters();
        parameters.Add("p_cursor", new RefCursorParameter());

        using var connection = OpenConnection();
        var rows = connection.Query(
            "PKG_CATALOG.SP_UNIT_GET_ALL",
            parameters,
            commandType: CommandType.StoredProcedure);

        return rows.Cast<IDictionary<string, object?>>()
            .Select(MapUnit)
            .ToList();
    }

    public Unit? GetById(int unitId) =>
        GetAll().FirstOrDefault(u => u.UnitId == unitId);

    public int Create(string unitName)
    {
        var parameters = new DynamicParameters();
        parameters.Add("p_unit_name", unitName, DbType.String);
        parameters.Add("p_unit_id", dbType: DbType.Int32, direction: ParameterDirection.Output);

        using var connection = OpenConnection();
        using var transaction = connection.BeginTransaction();

        connection.Execute(
            "PKG_CATALOG.SP_UNIT_CREATE",
            parameters,
            transaction,
            commandType: CommandType.StoredProcedure);

        var id = parameters.Get<int>("p_unit_id");
        transaction.Commit();
        return id;
    }

    public int Update(int unitId, string unitName)
    {
        var parameters = new DynamicParameters();
        parameters.Add("p_unit_id", unitId, DbType.Int32);
        parameters.Add("p_unit_name", unitName, DbType.String);
        parameters.Add("p_rows", dbType: DbType.Int32, direction: ParameterDirection.Output);

        using var connection = OpenConnection();
        using var transaction = connection.BeginTransaction();

        connection.Execute(
            "PKG_CATALOG.SP_UNIT_UPDATE",
            parameters,
            transaction,
            commandType: CommandType.StoredProcedure);

        var rows = parameters.Get<int>("p_rows");
        transaction.Commit();
        return rows;
    }

    public int Delete(int unitId)
    {
        var parameters = new DynamicParameters();
        parameters.Add("p_unit_id", unitId, DbType.Int32);
        parameters.Add("p_rows", dbType: DbType.Int32, direction: ParameterDirection.Output);

        using var connection = OpenConnection();
        using var transaction = connection.BeginTransaction();

        connection.Execute(
            "PKG_CATALOG.SP_UNIT_DELETE",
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

    private static Unit MapUnit(IDictionary<string, object?> row) => new()
    {
        UnitId = Convert.ToInt32(row["UNIT_ID"]),
        UnitName = Convert.ToString(row["UNIT_NAME"]) ?? string.Empty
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