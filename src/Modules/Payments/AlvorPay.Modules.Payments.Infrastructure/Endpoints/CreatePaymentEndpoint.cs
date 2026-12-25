using System.Diagnostics;
using AlvorPay.BuildingBlocks.Domain.Monetary;
using AlvorPay.BuildingBlocks.Domain.Results;
using AlvorPay.BuildingBlocks.Infrastructure.Authentication;
using AlvorPay.BuildingBlocks.Infrastructure.Http;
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

    public override async Task HandleAsync(CreatePaymentRequest req, CancellationToken ct)
    {
        Currency.TryFromCode(req.Currency, out Currency? currency);
        Result<CreatedPayment> result = await handler.HandleAsync(
            new CreatePayment(
                User.GetMerchantId(),
                User.GetApplicationId(),
                User.CanStartPayments(),
                req.IdempotencyKey!,
                req.MerchantReference!,
                new Money(req.Amount, currency!),
                CreatePaymentValidator.ParseMethod(req.Method)!.Value,
                req.CustomerPhoneNumber!,
                Activity.Current?.TraceId.ToString()),
            ct);
        if (!result.IsSuccess)
        {
            await Send.ResultAsync(result.Error.ToHttpResult());
            return;
        }

        if (result.Value.IsReplay)
        {
            HttpContext.Response.Headers["Idempotency-Replayed"] = "true";
        }

        PaymentView payment = result.Value.Payment;
        await Send.ResultAsync(TypedResults.Created($"/api/v1/payments/{payment.Id}", payment));
    }
}
