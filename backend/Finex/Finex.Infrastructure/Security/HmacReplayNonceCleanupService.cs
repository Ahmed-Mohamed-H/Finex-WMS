using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Finex.Infrastructure.Security;

public sealed class HmacReplayNonceCleanupService : BackgroundService
{
    private static readonly TimeSpan CleanupInterval = TimeSpan.FromMinutes(5);
    private const int BatchSize = 5_000;
    private const int MaxBatchesPerCycle = 20;

    private const string DeleteExpiredSql = """
        DELETE TOP (@batchSize)
        FROM [HmacReplayNonces]
        WHERE [ExpiresAtUtc] <= SYSUTCDATETIME();
        """;

    private readonly string _connectionString;
    private readonly ILogger<HmacReplayNonceCleanupService> _logger;

    public HmacReplayNonceCleanupService(
        string connectionString,
        ILogger<HmacReplayNonceCleanupService> logger)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);
        _connectionString = connectionString;
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(CleanupInterval);

        try
        {
            while (await timer.WaitForNextTickAsync(stoppingToken))
            {
                try
                {
                    var totalDeleted = 0;
                    for (var i = 0; i < MaxBatchesPerCycle && !stoppingToken.IsCancellationRequested; i++)
                    {
                        var deleted = await DeleteBatchAsync(stoppingToken);
                        totalDeleted += deleted;

                        if (deleted < BatchSize)
                            break;
                    }

                    if (totalDeleted > 0)
                    {
                        _logger.LogInformation(
                            "Cleaned up {Count} expired HMAC replay nonces.",
                            totalDeleted);
                    }
                }
                catch (Exception ex) when (!stoppingToken.IsCancellationRequested)
                {
                    _logger.LogWarning(ex, "Failed to clean up expired HMAC replay nonces.");
                }
            }
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
        {
            // Normal graceful shutdown.
        }
    }

    private async Task<int> DeleteBatchAsync(CancellationToken ct)
    {
        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync(ct);

        await using var command = new SqlCommand(DeleteExpiredSql, connection)
        {
            CommandTimeout = 30
        };
        command.Parameters.Add(new SqlParameter("@batchSize", SqlDbType.Int) { Value = BatchSize });

        return await command.ExecuteNonQueryAsync(ct);
    }
}