using System.Data.Common;

namespace StepCalc.Api.Data;

public interface IDbConnectionFactory
{
    ValueTask<DbConnection> OpenConnectionAsync(
        CancellationToken cancellationToken = default);
}
