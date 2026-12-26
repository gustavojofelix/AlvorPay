using AlvorPay.BuildingBlocks.Contracts.Access;
using AlvorPay.BuildingBlocks.Infrastructure.Authentication;
using AlvorPay.BuildingBlocks.Infrastructure.Http;
using AlvorPay.Modules.Payments.Application;
using AlvorPay.Modules.Payments.Domain;
using AlvorPay.Modules.Payments.Infrastructure.Persistence;
using FastEndpoints;
using Microsoft.AspNetCore.Http;

namespace AlvorPay.Modules.Payments.Infrastructure.Endpoints;

public sealed class ListPaymentsEndpoint(PaymentsDbContext context)
    : Endpoint<ListPaymentsRequest, CursorPage<PaymentView>>
{
    public override void Configure()
    {
        Get("payments");
        Permissions(MerchantPermissions.PaymentsRead);
        Description(builder => builder.ProducesProblem(StatusCodes.Status400BadRequest));
        Summary(summary => summary.Summary = "List payments, newest first");
    }

    public override async Task HandleAsync(ListPaymentsRequest req, CancellationToken ct)
    {
        List<Payment> rows = await context.ListAsync(req, merchantId: null, User.GetApplicationId(), ct);
        await Send.OkAsync(rows.ToPage(req.GetPageSize(), PaymentView.From, payment => payment.Id), ct);
    }
}
