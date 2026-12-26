using AlvorPay.BuildingBlocks.Contracts.Access;
using AlvorPay.BuildingBlocks.Infrastructure.Http;
using AlvorPay.Modules.Merchants.Contracts;
using AlvorPay.Modules.Payments.Domain;
using AlvorPay.Modules.Payments.Infrastructure.Persistence;
using FastEndpoints;

namespace AlvorPay.Modules.Payments.Infrastructure.Endpoints.Admin;

public sealed class ListAllPaymentsEndpoint(PaymentsDbContext context, IMerchantDirectory merchants)
    : Endpoint<ListAllPaymentsRequest, CursorPage<MonitoredPayment>>
{
    public override void Configure()
    {
        Get("admin/payments");
        Permissions(PlatformPermissions.PaymentsRead);
        Summary(summary => summary.Summary = "List payments of every merchant, newest first");
    }

    public override async Task HandleAsync(ListAllPaymentsRequest req, CancellationToken ct)
    {
        List<Payment> rows = await context.ListAsync(req, req.MerchantId, applicationId: null, ct);
        IReadOnlyDictionary<Guid, MonitoredPayment> payments = await merchants.DescribeAsync(rows, ct);
        await Send.OkAsync(rows.ToPage(req.GetPageSize(), row => payments[row.Id], row => row.Id), ct);
    }
}
