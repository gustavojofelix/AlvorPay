using AlvorPay.BuildingBlocks.Contracts.Access;
using AlvorPay.BuildingBlocks.Infrastructure.Http;
using AlvorPay.BuildingBlocks.Infrastructure.Persistence;
using AlvorPay.Modules.Payments.Application.Refunds;
using AlvorPay.Modules.Payments.Domain;
using AlvorPay.Modules.Payments.Infrastructure.Persistence;
using FastEndpoints;
using Microsoft.EntityFrameworkCore;

namespace AlvorPay.Modules.Payments.Infrastructure.Endpoints.Portal;

public sealed class ListRefundsEndpoint(PaymentsDbContext context)
    : Endpoint<ListRefundsRequest, CursorPage<RefundView>>
{
    public override void Configure()
    {
        Get("portal/merchants/{merchantId:guid}/refunds");
        Permissions(MerchantPermissions.RefundsRead);
        Summary(summary => summary.Summary = "List the refunds of a merchant, newest first");
    }

    public override async Task HandleAsync(ListRefundsRequest req, CancellationToken ct)
    {
        IQueryable<Refund> query = context.Refunds.AsNoTracking();
        if (EnumText.Parse<RefundStatus>(req.Status) is { } status)
        {
            query = query.Where(refund => refund.Status == status);
        }

        if (req.Cursor is { } cursor)
        {
            query = query.Where(refund => refund.Id < cursor);
        }

        int limit = req.GetPageSize();
        List<Refund> rows = await query.OrderByDescending(refund => refund.Id).Take(limit + 1).ToListAsync(ct);
        await Send.OkAsync(rows.ToPage(limit, RefundView.From, refund => refund.Id), ct);
    }
}
