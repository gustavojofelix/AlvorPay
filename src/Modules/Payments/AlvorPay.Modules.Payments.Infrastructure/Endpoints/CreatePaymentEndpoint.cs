using System.Diagnostics;
using AlvorPay.BuildingBlocks.Contracts.Access;
using AlvorPay.BuildingBlocks.Infrastructure.Authentication;
using AlvorPay.Modules.Payments.Application;
using AlvorPay.Modules.Payments.Application.Creation;
using FastEndpoints;
using Microsoft.AspNetCore.Http;

namespace AlvorPay.Modules.Payments.Infrastructure.Endpoints;

public sealed class CreatePaymentEndpoint(CreatePaymentHandler handler)
    : Endpoint<CreatePaymentRequest, PaymentView>
{
    public override void Configure()
    {
        Post("payments");
        Permissions(MerchantPermissions.PaymentsWrite);
        Description(builder => builder
            .Accepts<CreatePaymentRequest>("application/json")
            .Produces<PaymentView>(StatusCodes.Status201Created)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status403Forbidden)
            .ProducesProblem(StatusCodes.Status409Conflict)
            .ProducesProblem(StatusCodes.Status422UnprocessableEntity)
            .ProducesProblem(StatusCodes.Status429TooManyRequests), clearDefaults: true);
        Summary(summary =>
        {
            summary.Summary = "Create a payment";
            summary.Description =
                "Records the payment and answers at once with the status PENDING. The customer is asked to pay "
                + "afterwards, so read the payment to learn the outcome.";
        });
    }

    public override async Task HandleAsync(CreatePaymentRequest req, CancellationToken ct) =>
        await Send.ResultAsync((await handler.HandleAsync(
            req.ToCommand(User.GetMerchantId(), User.GetApplicationId(), Activity.Current?.TraceId.ToString()), ct))
            .ToHttpResult(HttpContext, payment => $"/api/v1/payments/{payment.Id}"));
}
