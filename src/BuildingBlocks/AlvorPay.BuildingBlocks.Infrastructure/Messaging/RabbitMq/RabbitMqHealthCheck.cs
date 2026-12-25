using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace AlvorPay.BuildingBlocks.Infrastructure.Messaging.RabbitMq;

internal sealed class RabbitMqHealthCheck(RabbitMqConnection connection) : IHealthCheck
{
    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = default)
    {
        try
        {
            await connection.GetAsync(cancellationToken);
            return HealthCheckResult.Healthy();
        }
        catch (BrokerUnavailableException exception)
        {
            return new HealthCheckResult(context.Registration.FailureStatus, "RabbitMQ is unavailable.", exception);
        }
    }
}
