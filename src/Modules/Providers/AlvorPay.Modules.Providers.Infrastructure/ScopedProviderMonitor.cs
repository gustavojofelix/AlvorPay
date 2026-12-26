using AlvorPay.BuildingBlocks.Contracts.Tenancy;
using AlvorPay.Modules.Providers.Application;
using AlvorPay.Modules.Providers.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace AlvorPay.Modules.Providers.Infrastructure;

internal sealed partial class ScopedProviderMonitor(
    IServiceScopeFactory scopeFactory,
    TimeProvider timeProvider,
    ILogger<ScopedProviderMonitor> logger) : IProviderMonitor
{
    public async Task RecordAsync(string providerCode, bool hasAnswered)
    {
        DateTimeOffset now = timeProvider.GetUtcNow();
        DateTimeOffset? answer = hasAnswered ? now : null;
        DateTimeOffset? fault = hasAnswered ? null : now;
        int faults = hasAnswered ? 0 : 1;
        try
        {
            await using AsyncServiceScope scope = scopeFactory.CreateAsyncScope();
            scope.ServiceProvider.GetRequiredService<TenantContext>().UsePlatform("Provider health");
            await scope.ServiceProvider.GetRequiredService<ProvidersDbContext>().Database.ExecuteSqlAsync(
                $"""
                INSERT INTO providers.provider_health AS health
                    (code, last_answer_at, last_fault_at, consecutive_faults)
                VALUES ({providerCode}, {answer}, {fault}, {faults})
                ON CONFLICT (code) DO UPDATE SET
                    last_answer_at = coalesce(excluded.last_answer_at, health.last_answer_at),
                    last_fault_at = coalesce(excluded.last_fault_at, health.last_fault_at),
                    consecutive_faults =
                        CASE WHEN {hasAnswered} THEN 0 ELSE health.consecutive_faults + 1 END
                """);
        }
#pragma warning disable CA1031 // The payment has its answer. Losing a measurement must not lose that.
        catch (Exception exception)
#pragma warning restore CA1031
        {
            LogNotRecorded(logger, exception, providerCode);
        }
    }

    [LoggerMessage(Level = LogLevel.Warning, Message = "The health of provider {Provider} was not recorded")]
    private static partial void LogNotRecorded(ILogger logger, Exception exception, string provider);
}
