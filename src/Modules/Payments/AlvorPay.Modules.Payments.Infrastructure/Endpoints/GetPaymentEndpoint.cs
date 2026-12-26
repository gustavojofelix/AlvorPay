using AlvorPay.BuildingBlocks.Contracts.Access;
using AlvorPay.BuildingBlocks.Infrastructure.Authentication;
using AlvorPay.BuildingBlocks.Infrastructure.Http;
using AlvorPay.Modules.Payments.Application;
using AlvorPay.Modules.Payments.Domain;
using AlvorPay.Modules.Payments.Infrastructure.Persistence;
using FastEndpoints;
using Microsoft.AspNetCore.Http;

namespace AlvorPay.Modules.Payments.Infrastructure.Endpoints;

public sealed class GetPaymentEndpoint(PaymentsDbContext context) : Endpoint<GetPaymentRequest, PaymentView>
{
    public override void Configure()
    {
        Get("payments/{id:guid}");
        Permissions(MerchantPermissions.PaymentsRead);
        Description(builder => builder.ProducesProblem(StatusCodes.Status404NotFound));
        Summary(summary => summary.Summary = "Get a payment");
    }

    public override async Task HandleAsync(GetPaymentRequest req, CancellationToken ct)
    {
        PaymentView? payment = await context.FindViewAsync(req.Id, User.GetApplicationId(), ct);
        await Send.ResultAsync(payment is null
            ? PaymentErrors.NotFound.ToHttpResult()
            : TypedResults.Ok(payment));
    }
}
