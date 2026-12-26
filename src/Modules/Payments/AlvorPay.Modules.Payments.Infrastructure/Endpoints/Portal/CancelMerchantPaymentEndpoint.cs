using System.Diagnostics;
using AlvorPay.BuildingBlocks.Contracts.Access;
using AlvorPay.BuildingBlocks.Domain.Results;
using AlvorPay.BuildingBlocks.Infrastructure.Http;
using AlvorPay.Modules.Payments.Application;
using AlvorPay.Modules.Payments.Application.Cancellation;
using FastEndpoints;
using Microsoft.AspNetCore.Http;

namespace AlvorPay.Modules.Payments.Infrastructure.Endpoints.Portal;

public sealed class CancelMerchantPaymentEndpoint(CancelPaymentHandler handler)
    : Endpoint<GetPaymentRequest, PaymentView>
{
    public override void Configure()
    {
        Post("portal/merchants/{merchantId:guid}/payments/{id:guid}/cancellation");
        Permissions(MerchantPermissions.PaymentsWrite);
        Description(builder => builder
            .Accepts<GetPaymentRequest>()
            .Produces<PaymentView>()
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status422UnprocessableEntity), clearDefaults: true);
        Summary(summary => summary.Summary = "Cancel a payment of a merchant");
    }

    public override async Task HandleAsync(GetPaymentRequest req, CancellationToken ct)
    {
        Result<PaymentView> result = await handler.HandleAsync(
            req.Id, applicationId: null, Activity.Current?.TraceId.ToString(), ct);
        await Send.ResultAsync(result.IsSuccess ? TypedResults.Ok(result.Value) : result.Error.ToHttpResult());
    }
}
