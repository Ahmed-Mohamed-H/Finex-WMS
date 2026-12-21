using System.Data;
using System.Security.Cryptography;
using System.Text;
using Finex.Application.Interfaces.Production;
using Microsoft.Data.SqlClient;

namespace Finex.Infrastructure.Security;

public sealed class SqlServerReplayProtectionStore : IReplayProtectionStore
{
    private static readonly TimeSpan MaxTtl = TimeSpan.FromDays(365);

    private const string ConsumeNonceSql = """
        SET NOCOUNT ON;

        DECLARE @now datetime2 = SYSUTCDATETIME();
        DECLARE @expiresAt datetime2 = DATEADD(MILLISECOND, @ttlMs, DATEADD(SECOND, @ttlSec, @now));

        BEGIN TRY
            INSERT INTO [HmacReplayNonces] ([NonceHash], [ExpiresAtUtc])
            VALUES (@nonceHash, @expiresAt);

            SELECT 1;
        END TRY
        BEGIN CATCH
            IF ERROR_NUMBER() IN (2601, 2627)
            BEGIN
                UPDATE [HmacReplayNonces]
                SET [ExpiresAtUtc] = @expiresAt
                WHERE [NonceHash] = @nonceHash
                  AND [ExpiresAtUtc] <= @now;

                SELECT CASE WHEN @@ROWCOUNT = 1 THEN 1 ELSE 0 END;
            END
            ELSE
                THROW;
        END CATCH
        """;

    private readonly string _connectionString;

    public SqlServerReplayProtectionStore(string connectionString)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);
        _connectionString = connectionString;
    }

    public async Task<bool> TryConsumeNonceAsync(
        string nonceKey,
        TimeSpan ttl,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(nonceKey);

        if (ttl <= TimeSpan.Zero || ttl > MaxTtl)
        {
            throw new ArgumentOutOfRangeException(
                nameof(ttl),
                $"TTL must be greater than zero and at most {MaxTtl.TotalDays:0} days.");
        }

        var totalMs = (long)Math.Ceiling(ttl.TotalMilliseconds);
        var ttlSeconds = (int)(totalMs / 1000);
        var ttlRemainingMs = (int)(totalMs % 1000);
        var nonceHash = SHA256.HashData(Encoding.UTF8.GetBytes(nonceKey));

        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);

        await using var command = new SqlCommand(ConsumeNonceSql, connection);
        command.Parameters.Add(new SqlParameter("@nonceHash", SqlDbType.Binary, 32) { Value = nonceHash });
        command.Parameters.Add(new SqlParameter("@ttlSec", SqlDbType.Int) { Value = ttlSeconds });
        command.Parameters.Add(new SqlParameter("@ttlMs", SqlDbType.Int) { Value = ttlRemainingMs });

        var scalar = await command.ExecuteScalarAsync(cancellationToken);
        return Convert.ToInt32(scalar) == 1;
    }
}