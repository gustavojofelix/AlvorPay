using AlvorPay.BuildingBlocks.Contracts.Access;
using AlvorPay.BuildingBlocks.Infrastructure.Http;
using AlvorPay.Modules.Payments.Application;
using AlvorPay.Modules.Payments.Domain;
using AlvorPay.Modules.Payments.Infrastructure.Persistence;
using FastEndpoints;

namespace AlvorPay.Modules.Payments.Infrastructure.Endpoints.Portal;

public sealed class ListMerchantPaymentsEndpoint(PaymentsDbContext context)
    : Endpoint<ListMerchantPaymentsRequest, CursorPage<PaymentView>>
{
    public override void Configure()
    {
        Get("portal/merchants/{merchantId:guid}/payments");
        Permissions(MerchantPermissions.PaymentsRead);
        Summary(summary => summary.Summary = "List the payments of a merchant, newest first");
    }

    public override async Task HandleAsync(ListMerchantPaymentsRequest req, CancellationToken ct)
    {
        List<Payment> rows = await context.ListAsync(req, merchantId: null, req.ApplicationId, ct);
        await Send.OkAsync(rows.ToPage(req.GetPageSize(), PaymentView.From, payment => payment.Id), ct);
    }
}
