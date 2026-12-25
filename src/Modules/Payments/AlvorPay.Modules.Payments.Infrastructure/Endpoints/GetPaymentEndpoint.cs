using AlvorPay.BuildingBlocks.Infrastructure.Authentication;
using AlvorPay.BuildingBlocks.Infrastructure.Http;
using AlvorPay.Modules.Payments.Application;
using AlvorPay.Modules.Payments.Domain;
using AlvorPay.Modules.Payments.Infrastructure.Persistence;
using FastEndpoints;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace AlvorPay.Modules.Payments.Infrastructure.Endpoints;

public sealed class GetPaymentEndpoint(PaymentsDbContext context) : Endpoint<GetPaymentRequest, PaymentView>
{
    public override void Configure()
    {
        Get("payments/{id:guid}");
        Description(builder => builder.ProducesProblem(StatusCodes.Status404NotFound));
        Summary(summary => summary.Summary = "Get a payment");
    }

    public override async Task HandleAsync(GetPaymentRequest req, CancellationToken ct)
    {
        // The tenant filter covers the merchant. A merchant's applications are also separate from each other.
        Guid applicationId = User.GetApplicationId();
        Payment? payment = await context.Payments.AsNoTracking()
            .SingleOrDefaultAsync(row => row.Id == req.Id && row.ApplicationId == applicationId, ct);
        await Send.ResultAsync(payment is null
            ? PaymentErrors.NotFound.ToHttpResult()
            : TypedResults.Ok(PaymentView.From(payment)));
    }
}
