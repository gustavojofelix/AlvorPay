using AlvorPay.BuildingBlocks.Infrastructure.Authentication;
using AlvorPay.Modules.Payments.Application;
using AlvorPay.Modules.Payments.Domain;
using AlvorPay.Modules.Payments.Infrastructure.Persistence;
using FastEndpoints;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace AlvorPay.Modules.Payments.Infrastructure.Endpoints;

public sealed class ListPaymentsEndpoint(PaymentsDbContext context) : Endpoint<ListPaymentsRequest, PaymentPage>
{
    private const int DefaultLimit = 20;

    public override void Configure()
    {
        Get("payments");
        Description(builder => builder.ProducesProblem(StatusCodes.Status400BadRequest));
        Summary(summary => summary.Summary = "List payments, newest first");
    }

    public override async Task HandleAsync(ListPaymentsRequest req, CancellationToken ct)
    {
        int limit = req.Limit ?? DefaultLimit;
        Guid applicationId = User.GetApplicationId();
        IQueryable<Payment> query =
            context.Payments.AsNoTracking().Where(payment => payment.ApplicationId == applicationId);
        if (req.MerchantReference is not null)
        {
            query = query.Where(payment => payment.MerchantReference == req.MerchantReference);
        }

        // IDs begin with their creation time, so ordering by ID orders by age.
        if (req.Cursor is { } cursor)
        {
            query = query.Where(payment => payment.Id < cursor);
        }

        List<Payment> rows = await query.OrderByDescending(payment => payment.Id).Take(limit + 1).ToListAsync(ct);
        List<PaymentView> items = [.. rows.Take(limit).Select(PaymentView.From)];
        await Send.OkAsync(new PaymentPage(items, rows.Count > limit ? items[^1].Id : null), ct);
    }
}
