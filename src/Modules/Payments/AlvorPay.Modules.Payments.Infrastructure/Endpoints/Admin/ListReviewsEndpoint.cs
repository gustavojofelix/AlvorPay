using AlvorPay.BuildingBlocks.Contracts.Access;
using AlvorPay.BuildingBlocks.Infrastructure.Http;
using AlvorPay.Modules.Merchants.Contracts;
using AlvorPay.Modules.Payments.Domain;
using AlvorPay.Modules.Payments.Infrastructure.Persistence;
using FastEndpoints;
using Microsoft.EntityFrameworkCore;

namespace AlvorPay.Modules.Payments.Infrastructure.Endpoints.Admin;

public sealed class ListReviewsEndpoint(PaymentsDbContext context, IMerchantDirectory merchants)
    : Endpoint<ListReviewsRequest, CursorPage<OpenReviewResponse>>
{
    public override void Configure()
    {
        Get("admin/reviews");
        Permissions(PlatformPermissions.PaymentsRead);
        Summary(summary => summary.Summary = "List open reviews, oldest first");
    }

    public override async Task HandleAsync(ListReviewsRequest req, CancellationToken ct)
    {
        int limit = req.GetPageSize();
        IQueryable<PaymentReview> query = context.Reviews.AsNoTracking().Where(review => review.ClosedAt == null);
        if (req.Cursor is { } cursor)
        {
            query = query.Where(review => review.Id > cursor);
        }

        List<PaymentReview> rows = await query.OrderBy(review => review.Id).Take(limit + 1).ToListAsync(ct);
        Guid[] ids = [.. rows.Select(review => review.PaymentId).Distinct()];
        List<Payment> payments =
            await context.Payments.AsNoTracking().Where(payment => ids.Contains(payment.Id)).ToListAsync(ct);
        IReadOnlyDictionary<Guid, MonitoredPayment> described = await merchants.DescribeAsync(payments, ct);
        await Send.OkAsync(
            rows.ToPage(
                limit,
                review => new OpenReviewResponse(ReviewResponse.From(review), described[review.PaymentId]),
                review => review.Id),
            ct);
    }
}
