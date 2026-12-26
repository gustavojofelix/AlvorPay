using AlvorPay.BuildingBlocks.Infrastructure.Authentication;
using AlvorPay.BuildingBlocks.Infrastructure.Http;
using AlvorPay.Modules.Payments.Domain;
using FastEndpoints;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;

namespace AlvorPay.Modules.Payments.Infrastructure.Endpoints.Checkout;

/// <summary>The page asks for it every few seconds while a payment is under way.</summary>
public sealed class ReadPublicCheckoutEndpoint(PublicCheckout checkout)
    : Endpoint<CheckoutSessionRequest, PublicCheckoutResponse>
{
    public override void Configure()
    {
        Get("checkout/sessions/{id:guid}");
        AllowAnonymous();
        Options(builder => builder.WithMetadata(new PublicRateLimitAttribute()));
        Description(builder => builder.ProducesProblem(StatusCodes.Status404NotFound));
        Summary(summary => summary.Summary = "Read a checkout session as a customer");
    }

    public override async Task HandleAsync(CheckoutSessionRequest req, CancellationToken ct)
    {
        PublicCheckoutResponse? response = await checkout.ReadAsync(req.Id, ct);
        HttpContext.Response.Headers.CacheControl = "no-store";
        await Send.ResultAsync(response is null
            ? PaymentErrors.SessionNotFound.ToHttpResult()
            : TypedResults.Ok(response));
    }
}
