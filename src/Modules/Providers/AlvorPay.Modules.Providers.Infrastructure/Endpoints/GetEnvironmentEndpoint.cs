using AlvorPay.BuildingBlocks.Infrastructure.Authentication;
using AlvorPay.Modules.Providers.Contracts;
using AlvorPay.Modules.Providers.Infrastructure.Mock;
using FastEndpoints;
using Microsoft.AspNetCore.Builder;

namespace AlvorPay.Modules.Providers.Infrastructure.Endpoints;

/// <summary>Every AlvorPay page asks this first, so that nobody takes a simulated payment for a real one.</summary>
public sealed class GetEnvironmentEndpoint(IPaymentProviders providers) : EndpointWithoutRequest<EnvironmentResponse>
{
    public override void Configure()
    {
        Get("environment");
        AllowAnonymous();
        Options(builder => builder.WithMetadata(new PublicRateLimitAttribute()));
        Summary(summary => summary.Summary = "Say whether this environment only simulates payments");
    }

    public override async Task HandleAsync(CancellationToken ct) =>
        await Send.OkAsync(new EnvironmentResponse(providers.Find(MockPaymentProvider.ProviderCode) is not null), ct);
}
