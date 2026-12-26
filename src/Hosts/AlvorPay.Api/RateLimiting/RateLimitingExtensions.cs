using System.Globalization;
using System.Threading.RateLimiting;
using AlvorPay.BuildingBlocks.Infrastructure.Authentication;
using Microsoft.Extensions.Options;

namespace AlvorPay.Api.RateLimiting;

internal static class RateLimitingExtensions
{
    private static readonly TimeSpan Window = TimeSpan.FromMinutes(1);

    /// <summary>Limits each application, and each address that has no valid key.</summary>
    public static IServiceCollection AddApiRateLimiting(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<RateLimitOptions>()
            .Bind(configuration.GetSection(RateLimitOptions.SectionName))
            .ValidateDataAnnotations()
            .ValidateOnStart();
        return services.AddRateLimiter(limiter =>
        {
            limiter.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
            limiter.OnRejected = (context, _) =>
            {
                if (context.Lease.TryGetMetadata(MetadataName.RetryAfter, out TimeSpan delay))
                {
                    context.HttpContext.Response.Headers.RetryAfter =
                        Math.Ceiling(delay.TotalSeconds).ToString(CultureInfo.InvariantCulture);
                }

                return ValueTask.CompletedTask;
            };
            limiter.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(SelectPartition);
        });
    }

    private static RateLimitPartition<string> SelectPartition(HttpContext context)
    {
        RateLimitOptions limits = context.RequestServices.GetRequiredService<IOptions<RateLimitOptions>>().Value;
        if (context.GetEndpoint()?.Metadata.GetMetadata<StrictRateLimitAttribute>() is not null)
        {
            return CreatePartition(
                $"strict:{context.Connection.RemoteIpAddress}", limits.StrictRequestsPerAddress);
        }

        if (context.GetEndpoint()?.Metadata.GetMetadata<PublicRateLimitAttribute>() is not null)
        {
            return CreatePartition(
                $"public:{context.Connection.RemoteIpAddress}", limits.PublicRequestsPerAddress);
        }

        if (context.User.IsPerson())
        {
            return CreatePartition($"user:{context.User.GetUserId()}", limits.RequestsPerUser);
        }

        return context.User.Identity?.IsAuthenticated == true
            ? CreatePartition($"application:{context.User.GetApplicationId()}", limits.RequestsPerApplication)
            : CreatePartition(
                $"address:{context.Connection.RemoteIpAddress}",
                limits.AnonymousRequestsPerAddress);
    }

    private static RateLimitPartition<string> CreatePartition(string key, int limit) =>
        RateLimitPartition.GetFixedWindowLimiter(key, _ => new FixedWindowRateLimiterOptions
        {
            PermitLimit = limit,
            Window = Window,
        });
}
