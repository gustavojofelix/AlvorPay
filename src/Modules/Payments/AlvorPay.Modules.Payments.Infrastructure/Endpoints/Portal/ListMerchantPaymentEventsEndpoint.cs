using AlvorPay.BuildingBlocks.Contracts.Access;
using AlvorPay.BuildingBlocks.Infrastructure.Http;
using AlvorPay.Modules.Payments.Domain;
using AlvorPay.Modules.Payments.Infrastructure.Persistence;
using FastEndpoints;
using Microsoft.AspNetCore.Http;

namespace AlvorPay.Modules.Payments.Infrastructure.Endpoints.Portal;

public sealed class ListMerchantPaymentEventsEndpoint(PaymentsDbContext context)
    : Endpoint<GetPaymentRequest, IReadOnlyList<PaymentEventResponse>>
{
    public override void Configure()
    {
        Get("portal/merchants/{merchantId:guid}/payments/{id:guid}/events");
        Permissions(MerchantPermissions.PaymentsRead);
        Description(builder => builder.ProducesProblem(StatusCodes.Status404NotFound));
        Summary(summary => summary.Summary = "List the status changes of a payment, oldest first");
    }

    public override async Task HandleAsync(GetPaymentRequest req, CancellationToken ct) =>
        await Send.ResultAsync(await context.FindViewAsync(req.Id, applicationId: null, ct) is null
            ? PaymentErrors.NotFound.ToHttpResult()
            : TypedResults.Ok(await context.GetEventsAsync(req.Id, ct)));
}
