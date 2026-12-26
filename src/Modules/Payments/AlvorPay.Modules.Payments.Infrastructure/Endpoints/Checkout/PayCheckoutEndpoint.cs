using AlvorPay.BuildingBlocks.Domain.Results;
using AlvorPay.BuildingBlocks.Infrastructure.Authentication;
using AlvorPay.BuildingBlocks.Infrastructure.Http;
using AlvorPay.BuildingBlocks.Infrastructure.Persistence;
using AlvorPay.Modules.Payments.Domain;
using FastEndpoints;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;

namespace AlvorPay.Modules.Payments.Infrastructure.Endpoints.Checkout;

/// <summary>Each call can send a request to someone's phone, so few are allowed.</summary>
public sealed class PayCheckoutEndpoint(PublicCheckout checkout)
    : Endpoint<PayCheckoutRequest, PublicCheckoutResponse>
{
    public override void Configure()
    {
        Post("checkout/sessions/{id:guid}/payments");
        AllowAnonymous();
        Options(builder => builder.WithMetadata(new StrictRateLimitAttribute()));
        Description(builder => builder
            .Accepts<PayCheckoutRequest>("application/json")
            .Produces<PublicCheckoutResponse>()
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status409Conflict)
            .ProducesProblem(StatusCodes.Status422UnprocessableEntity)
            .ProducesProblem(StatusCodes.Status429TooManyRequests), clearDefaults: true);
        Summary(summary =>
        {
            summary.Summary = "Pay a checkout session as a customer";
            summary.Description = "Answers when the payment is recorded, which says nothing about its result.";
        });
    }

    public override async Task HandleAsync(PayCheckoutRequest req, CancellationToken ct)
    {
        Result paid = await checkout.PayAsync(
            req.Id,
            EnumText.Parse<PaymentMethod>(req.Method)!.Value,
            req.CustomerPhoneNumber!,
            req.IdempotencyKey!,
            ct);
        await Send.ResultAsync(paid.IsSuccess
            ? TypedResults.Ok(await checkout.ReadAsync(req.Id, ct))
            : paid.Error.ToHttpResult());
    }
}
