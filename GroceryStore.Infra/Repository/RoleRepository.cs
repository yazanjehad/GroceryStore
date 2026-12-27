using System.Data;
using Dapper;
using GroceryStore.Core.Common;
using GroceryStore.Core.Models;
using GroceryStore.Core.Repository;
using Oracle.ManagedDataAccess.Client;

namespace GroceryStore.Infra.Repository;

public sealed class RoleRepository : IRoleRepository
{
    private readonly IDbContext _dbContext;

    public RoleRepository(IDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public List<Role> GetAll()
    {
        var parameters = new DynamicParameters();
        parameters.Add("p_cursor", new RefCursorParameter());

        using var connection = _dbContext.GetConnection;
        var rows = connection.Query(
            "PKG_AUTH_ROLE.SP_ROLE_GET_ALL",
            parameters,
            commandType: CommandType.StoredProcedure);

        return rows.Cast<IDictionary<string, object?>>()
            .Select(MapRole)
            .ToList();
    }

    public Role? GetById(int roleId)
    {
        var parameters = new DynamicParameters();
        parameters.Add("p_role_id", roleId, DbType.Int32);
        parameters.Add("p_cursor", new RefCursorParameter());

        using var connection = _dbContext.GetConnection;
        var row = (IDictionary<string, object?>?)connection.QuerySingleOrDefault(
            "PKG_AUTH_ROLE.SP_ROLE_GET_BY_ID",
            parameters,
            commandType: CommandType.StoredProcedure);

        return row is null ? null : MapRole(row);
    }

    public int Create(string roleName)
    {
        var parameters = new DynamicParameters();
        parameters.Add("p_role_name", roleName, DbType.String);
        parameters.Add("p_role_id", dbType: DbType.Int32, direction: ParameterDirection.Output);

        using var connection = _dbContext.GetConnection;
        using var transaction = connection.BeginTransaction();

        connection.Execute(
            "PKG_AUTH_ROLE.SP_ROLE_CREATE",
            parameters,
            transaction,
            commandType: CommandType.StoredProcedure);

        var roleId = parameters.Get<int>("p_role_id");
        transaction.Commit();
        return roleId;
    }

    public int Update(int roleId, string roleName)
    {
        var parameters = new DynamicParameters();
        parameters.Add("p_role_id", roleId, DbType.Int32);
        parameters.Add("p_role_name", roleName, DbType.String);
        parameters.Add("p_rows", dbType: DbType.Int32, direction: ParameterDirection.Output);

        using var connection = _dbContext.GetConnection;
        using var transaction = connection.BeginTransaction();

        connection.Execute(
            "PKG_AUTH_ROLE.SP_ROLE_UPDATE",
            parameters,
            transaction,
            commandType: CommandType.StoredProcedure);

        var affectedRows = parameters.Get<int>("p_rows");
        transaction.Commit();
        return affectedRows;
    }

    public int Delete(int roleId)
    {
        var parameters = new DynamicParameters();
        parameters.Add("p_role_id", roleId, DbType.Int32);
        parameters.Add("p_rows", dbType: DbType.Int32, direction: ParameterDirection.Output);

        using var connection = _dbContext.GetConnection;
        using var transaction = connection.BeginTransaction();

        connection.Execute(
            "PKG_AUTH_ROLE.SP_ROLE_DELETE",
            parameters,
            transaction,
            commandType: CommandType.StoredProcedure);

        var affectedRows = parameters.Get<int>("p_rows");
        transaction.Commit();
        return affectedRows;
    }

    private static Role MapRole(IDictionary<string, object?> row)
    {
        return new Role
        {
            RoleId = Convert.ToInt32(row["ROLE_ID"]),
            RoleName = (string)row["ROLE_NAME"]!
        };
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