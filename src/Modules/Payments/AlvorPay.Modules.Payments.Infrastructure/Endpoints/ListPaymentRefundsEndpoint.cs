using AlvorPay.BuildingBlocks.Contracts.Access;
using AlvorPay.BuildingBlocks.Infrastructure.Authentication;
using AlvorPay.BuildingBlocks.Infrastructure.Http;
using AlvorPay.Modules.Payments.Application.Refunds;
using AlvorPay.Modules.Payments.Domain;
using AlvorPay.Modules.Payments.Infrastructure.Persistence;
using FastEndpoints;
using Microsoft.AspNetCore.Http;

namespace AlvorPay.Modules.Payments.Infrastructure.Endpoints;

public sealed class ListPaymentRefundsEndpoint(PaymentsDbContext context)
    : Endpoint<GetPaymentRequest, IReadOnlyList<RefundView>>
{
    public override void Configure()
    {
        Get("payments/{id:guid}/refunds");
        Permissions(MerchantPermissions.RefundsRead);
        Description(builder => builder.ProducesProblem(StatusCodes.Status404NotFound));
        Summary(summary => summary.Summary = "List the refunds of a payment, oldest first");
    }

    public override async Task HandleAsync(GetPaymentRequest req, CancellationToken ct) =>
        await Send.ResultAsync(await context.FindViewAsync(req.Id, User.GetApplicationId(), ct) is null
            ? PaymentErrors.NotFound.ToHttpResult()
            : TypedResults.Ok(await context.GetRefundsAsync(req.Id, ct)));
}
