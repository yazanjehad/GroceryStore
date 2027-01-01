using System.Data;
using Dapper;
using GroceryStore.Core.Common;
using GroceryStore.Core.Models;
using GroceryStore.Core.Repository;
using Oracle.ManagedDataAccess.Client;

namespace GroceryStore.Infra.Repository;

public sealed class LoginRepository(IDbContext dbContext) : ILoginRepository
{
    public List<Login> GetAll()
    {
        var parameters = new DynamicParameters();
        parameters.Add("p_cursor", new RefCursorParameter());

        using var connection = OpenConnection();
        var rows = connection.Query(
            "PKG_AUTH_ROLE.SP_USER_GET_ALL",
            parameters,
            commandType: CommandType.StoredProcedure);

        return rows.Cast<IDictionary<string, object?>>()
            .Select(MapLogin)
            .ToList();
    }

    public Login? GetById(int userId)
    {
        var parameters = new DynamicParameters();
        parameters.Add("p_user_id", userId, DbType.Int32);
        parameters.Add("p_cursor", new RefCursorParameter());

        using var connection = OpenConnection();
        var row = (IDictionary<string, object?>?)connection.QuerySingleOrDefault(
            "PKG_AUTH_ROLE.SP_USER_GET_BY_ID",
            parameters,
            commandType: CommandType.StoredProcedure);

        return row is null ? null : MapLogin(row);
    }

    public Login? GetByEmail(string email)
    {
        var parameters = new DynamicParameters();
        parameters.Add("p_email", email, DbType.String);
        parameters.Add("p_cursor", new RefCursorParameter());

        using var connection = OpenConnection();
        var row = (IDictionary<string, object?>?)connection.QuerySingleOrDefault(
            "PKG_AUTH_ROLE.SP_USER_GET_BY_EMAIL",
            parameters,
            commandType: CommandType.StoredProcedure);

        return row is null ? null : MapLogin(row);
    }

    public int Register(int roleId, string fullName, string email, string passwordHash, string? phone = null)
    {
        var parameters = new DynamicParameters();
        parameters.Add("p_role_id", roleId, DbType.Int32);
        parameters.Add("p_full_name", fullName, DbType.String);
        parameters.Add("p_email", email, DbType.String);
        parameters.Add("p_password_hash", passwordHash, DbType.String);
        parameters.Add("p_phone", phone, DbType.String);
        parameters.Add("p_user_id", dbType: DbType.Int32, direction: ParameterDirection.Output);

        using var connection = OpenConnection();
        using var transaction = connection.BeginTransaction();

        try
        {
            connection.Execute(
                "PKG_AUTH_ROLE.SP_USER_REGISTER",
                parameters,
                transaction,
                commandType: CommandType.StoredProcedure);

            var userId = parameters.Get<int>("p_user_id");
            transaction.Commit();
            return userId;
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    public int SetActive(int userId, bool isActive)
    {
        var parameters = new DynamicParameters();
        parameters.Add("p_user_id", userId, DbType.Int32);
        parameters.Add("p_is_active", isActive ? 1 : 0, DbType.Int32);
        parameters.Add("p_rows", dbType: DbType.Int32, direction: ParameterDirection.Output);

        using var connection = OpenConnection();
        using var transaction = connection.BeginTransaction();

        try
        {
            connection.Execute(
                "PKG_AUTH_ROLE.SP_USER_SET_ACTIVE",
                parameters,
                transaction,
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

    public int UpdatePassword(int userId, string passwordHash)
    {
        var parameters = new DynamicParameters();
        parameters.Add("p_user_id", userId, DbType.Int32);
        parameters.Add("p_password_hash", passwordHash, DbType.String);
        parameters.Add("p_rows", dbType: DbType.Int32, direction: ParameterDirection.Output);

        using var connection = OpenConnection();
        using var transaction = connection.BeginTransaction();

        try
        {
            connection.Execute(
                "PKG_AUTH_ROLE.SP_USER_UPDATE_PASSWORD",
                parameters,
                transaction,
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
        {
            connection.Open();
        }
        return connection;
    }

    private static Login MapLogin(IDictionary<string, object?> row)
    {
        var login = new Login
        {
            UserId = Convert.ToInt32(row["USER_ID"]),
            RoleId = Convert.ToInt32(row["ROLE_ID"]),
            FullName = (string)row["FULL_NAME"]!,
            Email = (string)row["EMAIL"]!,
            Phone = row.TryGetValue("PHONE", out var phone) && phone is not DBNull and not null
                ? (string)phone
                : null,
            IsActive = row.TryGetValue("IS_ACTIVE", out var isActive) && isActive is not DBNull and not null
                ? Convert.ToInt32(isActive) != 0
                : null
        };

        if (row.TryGetValue("PASSWORD_HASH", out var passwordHash) && passwordHash is not DBNull and not null)
        {
            login.PasswordHash = (string)passwordHash;
        }

        if (row.TryGetValue("CREATED_AT", out var createdAt) && createdAt is not DBNull and not null)
        {
            login.CreatedAt = Convert.ToDateTime(createdAt);
        }

        if (row.TryGetValue("ROLE_NAME", out var roleName) && roleName is not DBNull and not null)
        {
            login.Role = new Role
            {
                RoleId = login.RoleId,
                RoleName = (string)roleName
            };
        }

        return login;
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