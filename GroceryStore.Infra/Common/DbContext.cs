using System.Data.Common;
using GroceryStore.Core.Common;
using Microsoft.Extensions.Configuration;
using Oracle.ManagedDataAccess.Client;

namespace GroceryStore.Infra.Common;

public sealed class DbContext : IDbContext
{
    private readonly string _connectionString;

    public DbContext(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Missing connection string: DefaultConnection");
    }

    public DbConnection GetConnection
    {
        get
        {
            var conn = new OracleConnection(_connectionString);
            conn.Open();
            return conn;
        }
    }
}