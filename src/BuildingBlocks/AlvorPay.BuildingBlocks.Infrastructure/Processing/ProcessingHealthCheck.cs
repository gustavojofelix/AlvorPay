using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Hosting;

namespace AlvorPay.BuildingBlocks.Infrastructure.Processing;

/// <summary>Reports a worker that keeps failing or hangs, which a check of the database alone would miss.</summary>
public sealed class ProcessingHealthCheck(IServiceProvider services) : IHealthCheck
{
    /// <summary>Longer than any provider timeout and lease.</summary>
    public static readonly TimeSpan MaxSilence = TimeSpan.FromMinutes(10);

    public Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = default)
    {
        string[] silent =
        [
            .. services.GetServices<IHostedService>().OfType<PollingWorker>()
                .Where(worker => worker.SinceLastPass > MaxSilence)
                .Select(worker => worker.GetType().Name),
        ];
        return Task.FromResult(silent.Length == 0
            ? HealthCheckResult.Healthy()
            : HealthCheckResult.Unhealthy($"No successful pass for too long: {string.Join(", ", silent)}."));
    }
}
