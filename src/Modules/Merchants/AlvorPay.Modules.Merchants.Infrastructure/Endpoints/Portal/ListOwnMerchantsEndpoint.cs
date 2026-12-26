using AlvorPay.BuildingBlocks.Infrastructure.Authentication;
using AlvorPay.Modules.Identity.Contracts;
using AlvorPay.Modules.Merchants.Contracts;
using FastEndpoints;

namespace AlvorPay.Modules.Merchants.Infrastructure.Endpoints.Portal;

public sealed class ListOwnMerchantsEndpoint(IMerchantAccess access, IMerchantDirectory directory)
    : EndpointWithoutRequest<IReadOnlyList<OwnMerchantResponse>>
{
    public override void Configure()
    {
        Get("portal/merchants");
        Summary(summary => summary.Summary = "List the merchants you belong to");
    }

    public override async Task HandleAsync(CancellationToken ct)
    {
        IReadOnlyList<MerchantMembership> memberships = await access.ListMerchantsAsync(User.GetUserId(), ct);
        IReadOnlyDictionary<Guid, MerchantSummary> names =
            await directory.FindAsync([.. memberships.Select(row => row.MerchantId)], ct);
        await Send.OkAsync(
            [
                .. memberships.Where(row => names.ContainsKey(row.MerchantId))
                    .Select(row => new OwnMerchantResponse(
                        row.MerchantId, names[row.MerchantId].Name, names[row.MerchantId].Status, row.Role))
                    .OrderBy(row => row.Name, StringComparer.OrdinalIgnoreCase),
            ],
            ct);
    }
}
