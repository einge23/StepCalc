using System.Data.Common;
using Microsoft.Data.SqlClient;

namespace StepCalc.Api.Data;

public sealed class SqlServerDbConnectionFactory(IConfiguration configuration)
    : IDbConnectionFactory
{
    private readonly string _connectionString =
        configuration.GetConnectionString("StepCalc")
        ?? throw new InvalidOperationException(
            "Connection string 'StepCalc' is not configured.");

    public async ValueTask<DbConnection> OpenConnectionAsync(
        CancellationToken cancellationToken = default)
    {
        var connection = new SqlConnection(_connectionString);

        await connection.OpenAsync(cancellationToken);

        return connection;
    }
}
