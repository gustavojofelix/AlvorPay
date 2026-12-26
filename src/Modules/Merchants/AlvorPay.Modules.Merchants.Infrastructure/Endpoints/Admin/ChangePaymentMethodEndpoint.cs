using AlvorPay.BuildingBlocks.Contracts.Access;
using AlvorPay.BuildingBlocks.Infrastructure.Http;
using AlvorPay.Modules.Merchants.Application.Merchants;
using FastEndpoints;

namespace AlvorPay.Modules.Merchants.Infrastructure.Endpoints.Admin;

public sealed class ChangePaymentMethodEndpoint(ChangePaymentMethodHandler handler)
    : Endpoint<ChangePaymentMethodRequest>
{
    public override void Configure()
    {
        Put("admin/merchants/{merchantId:guid}/payment-methods/{method}");
        Permissions(PlatformPermissions.MerchantsWrite);
        Summary(summary => summary.Summary = "Enable or disable a payment method for new payments");
    }

    public override async Task HandleAsync(ChangePaymentMethodRequest req, CancellationToken ct) =>
        await Send.ResultAsync((await handler.HandleAsync(
            new ChangePaymentMethod(req.MerchantId, req.Method, req.IsEnabled is true, HttpContext.GetActor()), ct))
            .ToHttpResult());
}
