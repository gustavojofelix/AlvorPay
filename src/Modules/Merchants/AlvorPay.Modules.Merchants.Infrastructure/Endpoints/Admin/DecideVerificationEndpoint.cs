using AlvorPay.BuildingBlocks.Contracts.Access;
using AlvorPay.BuildingBlocks.Infrastructure.Http;
using AlvorPay.Modules.Merchants.Application.Merchants;
using FastEndpoints;

namespace AlvorPay.Modules.Merchants.Infrastructure.Endpoints.Admin;

public sealed class DecideVerificationEndpoint(MerchantAdministration administration)
    : Endpoint<DecideVerificationRequest>
{
    public override void Configure()
    {
        Put("admin/merchants/{merchantId:guid}/verification");
        Permissions(PlatformPermissions.MerchantsWrite);
        Summary(summary => summary.Summary = "Accept or send back the details of a merchant");
    }

    public override async Task HandleAsync(DecideVerificationRequest req, CancellationToken ct) =>
        await Send.ResultAsync((await administration.DecideVerificationAsync(
            req.MerchantId, req.IsAccepted is true, req.Note, HttpContext.GetActor(), ct)).ToHttpResult());
}
