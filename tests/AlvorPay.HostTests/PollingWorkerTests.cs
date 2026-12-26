using AlvorPay.BuildingBlocks.Infrastructure.Processing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging.Abstractions;

namespace AlvorPay.HostTests;

public sealed class PollingWorkerTests
{
    [Theory]
    [InlineData(false, HealthStatus.Unhealthy)]
    [InlineData(true, HealthStatus.Healthy)]
    public async Task A_worker_that_only_fails_is_reported(bool works, HealthStatus expected)
    {
        CancellationToken cancellationToken = TestContext.Current.CancellationToken;
        ManualTime time = new();
        TaskCompletionSource passed = new(TaskCreationOptions.RunContinuationsAsynchronously);
        using SomeWorker worker = new(time, works, passed);
        await using ServiceProvider services =
            new ServiceCollection().AddSingleton<IHostedService>(worker).BuildServiceProvider();
        time.Advance(ProcessingHealthCheck.MaxSilence + TimeSpan.FromSeconds(1));

        await worker.StartAsync(cancellationToken);
        await passed.Task.WaitAsync(cancellationToken);
        await worker.StopAsync(cancellationToken);
        HealthCheckResult result = await new ProcessingHealthCheck(services)
            .CheckHealthAsync(new HealthCheckContext(), cancellationToken);

        Assert.Equal(expected, result.Status);
    }

    private sealed class ManualTime : TimeProvider
    {
        private long _ticks = 1;

        public override long TimestampFrequency => TimeSpan.TicksPerSecond;

        public override long GetTimestamp() => _ticks;

        public void Advance(TimeSpan time) => _ticks += time.Ticks;
    }

    private sealed class SomeWorker(TimeProvider time, bool works, TaskCompletionSource passed)
        : PollingWorker(maxConcurrency: 1, TimeSpan.FromMinutes(1), NullLogger.Instance, time)
    {
        protected override Task<bool> ProcessNextAsync(CancellationToken cancellationToken)
        {
            passed.TrySetResult();
            return works ? Task.FromResult(false) : throw new InvalidOperationException("Always fails.");
        }
    }
}
