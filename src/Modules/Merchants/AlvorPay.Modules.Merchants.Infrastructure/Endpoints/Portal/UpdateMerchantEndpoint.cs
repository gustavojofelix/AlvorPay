using AlvorPay.BuildingBlocks.Contracts.Access;
using AlvorPay.BuildingBlocks.Infrastructure.Http;
using AlvorPay.Modules.Merchants.Application.Merchants;
using AlvorPay.Modules.Merchants.Domain;
using FastEndpoints;

namespace AlvorPay.Modules.Merchants.Infrastructure.Endpoints.Portal;

public sealed class UpdateMerchantEndpoint(MerchantAdministration administration) : Endpoint<UpdateMerchantRequest>
{
    public override void Configure()
    {
        Put("portal/merchants/{merchantId:guid}");
        Permissions(MerchantPermissions.MerchantWrite);
        Summary(summary => summary.Summary = "Replace the details of a merchant");
    }

    public override async Task HandleAsync(UpdateMerchantRequest req, CancellationToken ct) =>
        await Send.ResultAsync((await administration.UpdateAsync(
            req.MerchantId,
            req.Name ?? string.Empty,
            new MerchantProfile(
                Clean(req.LegalName),
                Clean(req.TaxNumber),
                Clean(req.Address),
                Clean(req.Website),
                Clean(req.ContactName),
                Clean(req.ContactEmail),
                Clean(req.ContactPhone)),
            HttpContext.GetActor(),
            ct)).ToHttpResult());

    private static string? Clean(string? text) => string.IsNullOrWhiteSpace(text) ? null : text.Trim();
}
