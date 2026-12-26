using AlvorPay.BuildingBlocks.Contracts.Access;
using AlvorPay.BuildingBlocks.Infrastructure.Http;
using AlvorPay.BuildingBlocks.Infrastructure.Persistence;
using AlvorPay.Modules.Merchants.Application.Merchants;
using AlvorPay.Modules.Merchants.Domain;
using FastEndpoints;

namespace AlvorPay.Modules.Merchants.Infrastructure.Endpoints.Admin;

public sealed class ChangeMerchantStatusEndpoint(ChangeMerchantStatusHandler handler)
    : Endpoint<ChangeMerchantStatusRequest>
{
    public override void Configure()
    {
        Put("admin/merchants/{merchantId:guid}/status");
        Permissions(PlatformPermissions.MerchantsWrite);
        Summary(summary => summary.Summary = "Suspend or reactivate a merchant");
    }

    public override async Task HandleAsync(ChangeMerchantStatusRequest req, CancellationToken ct) =>
        await Send.ResultAsync((await handler.HandleAsync(
            new ChangeMerchantStatus(
                req.MerchantId, EnumText.Parse<MerchantStatus>(req.Status)!.Value, HttpContext.GetActor()),
            ct)).ToHttpResult());
}
