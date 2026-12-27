using System.Data;
using Dapper;
using GroceryStore.Core.Common;
using GroceryStore.Core.Models;
using GroceryStore.Core.Repository;
using Oracle.ManagedDataAccess.Client;

namespace GroceryStore.Infra.Repository;

public sealed class UnitRepository : IUnitRepository
{
    private readonly IDbContext _dbContext;

    public UnitRepository(IDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public List<Unit> GetAllUnits()
    {
        var parameters = new DynamicParameters();
        parameters.Add("p_cursor", new RefCursorParameter());

        using var connection = _dbContext.GetConnection;
        var rows = connection.Query(
            "PKG_CATALOG.SP_UNIT_GET_ALL",
            parameters,
            commandType: CommandType.StoredProcedure);

        return rows.Cast<IDictionary<string, object?>>()
            .Select(row => new Unit
            {
                UnitId = Convert.ToInt32(row["UNIT_ID"]),
                UnitName = (string)row["UNIT_NAME"]!
            })
            .ToList();
    }

    public int CreateUnit(Unit unit)
    {
        var parameters = new DynamicParameters();
        parameters.Add("p_unit_name", unit.UnitName, DbType.String);
        parameters.Add("p_unit_id", dbType: DbType.Int32, direction: ParameterDirection.Output);

        using var connection = _dbContext.GetConnection;
        using var transaction = connection.BeginTransaction();
        connection.Execute(
            "PKG_CATALOG.SP_UNIT_CREATE",
            parameters,
            transaction,
            commandType: CommandType.StoredProcedure);

        var unitId = parameters.Get<int>("p_unit_id");
        transaction.Commit();
        return unitId;
    }

    public int UpdateUnit(Unit unit)
    {
        var parameters = new DynamicParameters();
        parameters.Add("p_unit_id", unit.UnitId, DbType.Int32);
        parameters.Add("p_unit_name", unit.UnitName, DbType.String);
        parameters.Add("p_rows", dbType: DbType.Int32, direction: ParameterDirection.Output);

        using var connection = _dbContext.GetConnection;
        using var transaction = connection.BeginTransaction();
        connection.Execute(
            "PKG_CATALOG.SP_UNIT_UPDATE",
            parameters,
            transaction,
            commandType: CommandType.StoredProcedure);

        var affectedRows = parameters.Get<int>("p_rows");
        transaction.Commit();
        return affectedRows;
    }

    public int DeleteUnit(int unitId)
    {
        var parameters = new DynamicParameters();
        parameters.Add("p_unit_id", unitId, DbType.Int32);
        parameters.Add("p_rows", dbType: DbType.Int32, direction: ParameterDirection.Output);

        using var connection = _dbContext.GetConnection;
        using var transaction = connection.BeginTransaction();
        connection.Execute(
            "PKG_CATALOG.SP_UNIT_DELETE",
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