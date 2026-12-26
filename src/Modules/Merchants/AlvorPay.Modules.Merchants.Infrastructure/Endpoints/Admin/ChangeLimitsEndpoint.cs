using AlvorPay.BuildingBlocks.Contracts.Access;
using AlvorPay.BuildingBlocks.Infrastructure.Http;
using AlvorPay.Modules.Merchants.Application.Merchants;
using AlvorPay.Modules.Merchants.Domain;
using FastEndpoints;

namespace AlvorPay.Modules.Merchants.Infrastructure.Endpoints.Admin;

public sealed class ChangeLimitsEndpoint(MerchantAdministration administration) : Endpoint<ChangeLimitsRequest>
{
    public override void Configure()
    {
        Put("admin/merchants/{merchantId:guid}/limits");
        Permissions(PlatformPermissions.MerchantsWrite);
        Summary(summary => summary.Summary = "Limit the payments of a merchant");
    }

    public override async Task HandleAsync(ChangeLimitsRequest req, CancellationToken ct) =>
        await Send.ResultAsync((await administration.ChangeLimitsAsync(
            req.MerchantId,
            new PaymentLimits(req.MinAmount, req.MaxAmount, req.DailyAmount),
            HttpContext.GetActor(),
            ct)).ToHttpResult());
}
