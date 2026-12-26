using AlvorPay.BuildingBlocks.Contracts.Access;
using AlvorPay.BuildingBlocks.Infrastructure.Http;
using AlvorPay.Modules.Merchants.Application.Merchants;
using FastEndpoints;

namespace AlvorPay.Modules.Merchants.Infrastructure.Endpoints.Portal;

public sealed class RequestVerificationEndpoint(MerchantAdministration administration) : Endpoint<MerchantRequest>
{
    public override void Configure()
    {
        Post("portal/merchants/{merchantId:guid}/verification-requests");
        Permissions(MerchantPermissions.MerchantWrite);
        Summary(summary => summary.Summary = "Ask Alvor to verify a merchant");
    }

    public override async Task HandleAsync(MerchantRequest req, CancellationToken ct) => await Send.ResultAsync(
        (await administration.RequestVerificationAsync(req.MerchantId, HttpContext.GetActor(), ct)).ToHttpResult());
}
