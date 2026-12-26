using System.Diagnostics;
using AlvorPay.BuildingBlocks.Contracts.Access;
using AlvorPay.BuildingBlocks.Domain.Results;
using AlvorPay.BuildingBlocks.Infrastructure.Authentication;
using AlvorPay.BuildingBlocks.Infrastructure.Http;
using AlvorPay.Modules.Payments.Application;
using AlvorPay.Modules.Payments.Application.Cancellation;
using FastEndpoints;
using Microsoft.AspNetCore.Http;

namespace AlvorPay.Modules.Payments.Infrastructure.Endpoints;

public sealed class CancelPaymentEndpoint(CancelPaymentHandler handler) : Endpoint<GetPaymentRequest, PaymentView>
{
    public override void Configure()
    {
        Post("payments/{id:guid}/cancellation");
        Permissions(MerchantPermissions.PaymentsWrite);
        Description(builder => builder
            .Accepts<GetPaymentRequest>()
            .Produces<PaymentView>()
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status409Conflict)
            .ProducesProblem(StatusCodes.Status422UnprocessableEntity), clearDefaults: true);
        Summary(summary =>
        {
            summary.Summary = "Cancel a payment";
            summary.Description =
                "Cancels at once when the payment was not sent to the provider. Otherwise the provider is asked, "
                + "so the status stays the same for now, and the payment can still succeed.";
        });
    }

    public override async Task HandleAsync(GetPaymentRequest req, CancellationToken ct)
    {
        Result<PaymentView> result = await handler.HandleAsync(
            req.Id, User.GetApplicationId(), Activity.Current?.TraceId.ToString(), ct);
        await Send.ResultAsync(result.IsSuccess ? TypedResults.Ok(result.Value) : result.Error.ToHttpResult());
    }
}
