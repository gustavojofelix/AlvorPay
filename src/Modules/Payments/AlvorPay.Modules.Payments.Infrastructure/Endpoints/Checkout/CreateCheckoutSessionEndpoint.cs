using AlvorPay.BuildingBlocks.Contracts.Access;
using AlvorPay.BuildingBlocks.Domain.Monetary;
using AlvorPay.BuildingBlocks.Infrastructure.Authentication;
using AlvorPay.Modules.Payments.Application.Checkout;
using FastEndpoints;
using Microsoft.AspNetCore.Http;

namespace AlvorPay.Modules.Payments.Infrastructure.Endpoints.Checkout;

public sealed class CreateCheckoutSessionEndpoint(CheckoutHandler handler)
    : Endpoint<CreateCheckoutSessionRequest, CheckoutSessionView>
{
    public override void Configure()
    {
        Post("checkout-sessions");
        Permissions(MerchantPermissions.CheckoutWrite);
        Description(builder => builder
            .Accepts<CreateCheckoutSessionRequest>("application/json")
            .Produces<CheckoutSessionView>(StatusCodes.Status201Created)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status403Forbidden)
            .ProducesProblem(StatusCodes.Status409Conflict)
            .ProducesProblem(StatusCodes.Status422UnprocessableEntity), clearDefaults: true);
        Summary(summary =>
        {
            summary.Summary = "Create a checkout session";
            summary.Description =
                "Send the customer to its address. The customer chooses only the method and the phone number.";
        });
    }

    public override async Task HandleAsync(CreateCheckoutSessionRequest req, CancellationToken ct)
    {
        Currency.TryFromCode(req.Currency, out Currency? currency);
        CreateCheckoutSession command = new(
            User.GetMerchantId(),
            User.GetApplicationId(),
            req.IdempotencyKey!,
            req.MerchantReference!,
            new Money(req.Amount, currency!),
            req.Methods ?? [],
            req.ToDetails(),
            req.GetLifetime());
        await Send.ResultAsync((await handler.CreateAsync(command, ct))
            .ToHttpResult(HttpContext, session => $"/api/v1/checkout-sessions/{session.Id}"));
    }
}
