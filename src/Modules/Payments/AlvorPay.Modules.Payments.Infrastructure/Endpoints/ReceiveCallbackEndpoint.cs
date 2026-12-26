using AlvorPay.BuildingBlocks.Domain.Results;
using AlvorPay.BuildingBlocks.Infrastructure.Authentication;
using AlvorPay.BuildingBlocks.Infrastructure.Http;
using AlvorPay.Modules.Payments.Infrastructure.Processing;
using AlvorPay.Modules.Providers.Contracts;
using FastEndpoints;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;

namespace AlvorPay.Modules.Payments.Infrastructure.Endpoints;

/// <summary>
/// Receives messages from providers. They have no API key, so the adapter must prove who sent each one. An
/// unproven message changes nothing.
/// </summary>
public sealed class ReceiveCallbackEndpoint(IPaymentProviders providers, ProviderCallbackReceiver receiver)
    : EndpointWithoutRequest
{
    private const int MaxBodyBytes = 64 * 1024;

    private static readonly Error Unproven = new(
        "CALLBACK_NOT_VERIFIED", "The message could not be verified.", ErrorType.Unauthenticated);

    public override void Configure()
    {
        Post("provider-callbacks/{provider}");
        AllowAnonymous();
        Description(builder => builder
            .Produces(StatusCodes.Status204NoContent)
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status404NotFound), clearDefaults: true);
        Options(builder => builder.WithMetadata(new PublicRateLimitAttribute(), new RequestLimitMetadata(MaxBodyBytes)));
        Summary(summary => summary.Summary = "Receive a result from a payment provider");
    }

    public override async Task HandleAsync(CancellationToken ct)
    {
        string providerCode = Route<string>("provider") ?? string.Empty;
        using MemoryStream body = new();
        await HttpContext.Request.Body.CopyToAsync(body, ct);
        Dictionary<string, string> headers = HttpContext.Request.Headers.ToDictionary(
            header => header.Key, header => header.Value.ToString(), StringComparer.OrdinalIgnoreCase);
        VerifiedCallback? callback =
            providers.ReadCallback(providerCode, new ProviderCallback(headers, body.ToArray()));
        await Send.ResultAsync(callback is null
            ? Unproven.ToHttpResult()
            : (await receiver.ApplyAsync(providerCode, callback, ct)).ToHttpResult());
    }
}
