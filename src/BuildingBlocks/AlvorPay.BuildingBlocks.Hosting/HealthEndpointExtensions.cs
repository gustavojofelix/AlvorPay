using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.Routing;

namespace AlvorPay.BuildingBlocks.Hosting;

public static class HealthEndpointExtensions
{
    /// <summary>
    /// Maps <c>/health/live</c>, which shows that the process responds, and <c>/health/ready</c>, which also
    /// checks its dependencies. Both return only a status word, never the cause.
    /// </summary>
    public static IEndpointRouteBuilder MapHealthEndpoints(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapHealthChecks("/health/live", new HealthCheckOptions { Predicate = _ => false })
            .DisableRateLimiting();
        endpoints.MapHealthChecks(
            "/health/ready",
            new HealthCheckOptions { Predicate = check => check.Tags.Contains("ready") })
            .DisableRateLimiting();
        return endpoints;
    }
}
