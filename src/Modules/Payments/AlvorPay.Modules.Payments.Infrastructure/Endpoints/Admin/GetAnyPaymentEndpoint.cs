using AlvorPay.BuildingBlocks.Contracts.Access;
using AlvorPay.BuildingBlocks.Infrastructure.Http;
using AlvorPay.Modules.Merchants.Contracts;
using AlvorPay.Modules.Payments.Domain;
using AlvorPay.Modules.Payments.Infrastructure.Persistence;
using FastEndpoints;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace AlvorPay.Modules.Payments.Infrastructure.Endpoints.Admin;

public sealed class GetAnyPaymentEndpoint(PaymentsDbContext context, IMerchantDirectory merchants)
    : Endpoint<GetPaymentRequest, MonitoredPaymentDetails>
{
    public override void Configure()
    {
        Get("admin/payments/{id:guid}");
        Permissions(PlatformPermissions.PaymentsRead);
        Description(builder => builder.ProducesProblem(StatusCodes.Status404NotFound));
        Summary(summary => summary.Summary = "Get a payment with its history, refunds and reviews");
    }

    public override async Task HandleAsync(GetPaymentRequest req, CancellationToken ct)
    {
        Payment? payment = await context.Payments.AsNoTracking().Include(row => row.Reviews)
            .SingleOrDefaultAsync(row => row.Id == req.Id, ct);
        if (payment is null)
        {
            await Send.ResultAsync(PaymentErrors.NotFound.ToHttpResult());
            return;
        }

        IReadOnlyDictionary<Guid, MonitoredPayment> described = await merchants.DescribeAsync([payment], ct);
        await Send.OkAsync(
            new MonitoredPaymentDetails(described[payment.Id])
            {
                Provider = payment.ProviderCode,
                Reviews = [.. payment.Reviews.OrderBy(review => review.Id).Select(ReviewResponse.From)],
                Events = await context.GetEventsAsync(payment.Id, ct),
                Refunds = await context.GetRefundsAsync(payment.Id, ct),
            },
            ct);
    }
}
