using AlvorPay.BuildingBlocks.Contracts.Access;
using AlvorPay.BuildingBlocks.Infrastructure.Authentication;
using AlvorPay.BuildingBlocks.Infrastructure.Http;
using AlvorPay.Modules.Payments.Application;
using AlvorPay.Modules.Payments.Application.Checkout;
using AlvorPay.Modules.Payments.Domain;
using AlvorPay.Modules.Payments.Infrastructure.Persistence;
using FastEndpoints;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace AlvorPay.Modules.Payments.Infrastructure.Endpoints.Checkout;

public sealed class GetCheckoutSessionEndpoint(
    PaymentsDbContext context,
    PaymentOptions options,
    TimeProvider timeProvider) : Endpoint<CheckoutSessionRequest, CheckoutSessionView>
{
    public override void Configure()
    {
        Get("checkout-sessions/{id:guid}");
        Permissions(MerchantPermissions.CheckoutWrite);
        Description(builder => builder.ProducesProblem(StatusCodes.Status404NotFound));
        Summary(summary => summary.Summary = "Get a checkout session");
    }

    public override async Task HandleAsync(CheckoutSessionRequest req, CancellationToken ct)
    {
        Guid applicationId = User.GetApplicationId();
        CheckoutSession? session = await context.CheckoutSessions.AsNoTracking()
            .SingleOrDefaultAsync(row => row.Id == req.Id && row.ApplicationId == applicationId, ct);
        if (session is null)
        {
            await Send.ResultAsync(PaymentErrors.SessionNotFound.ToHttpResult());
            return;
        }

        Payment? latest = await context.Payments.AsNoTracking().Where(row => row.CheckoutSessionId == session.Id)
            .OrderByDescending(row => row.Id).FirstOrDefaultAsync(ct);
        await Send.OkAsync(
            CheckoutSessionView.From(session, latest, options.CheckoutUrl, timeProvider.GetUtcNow()), ct);
    }
}
