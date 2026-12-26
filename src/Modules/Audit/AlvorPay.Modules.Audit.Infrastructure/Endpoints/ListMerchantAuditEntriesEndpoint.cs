using AlvorPay.BuildingBlocks.Contracts.Access;
using AlvorPay.BuildingBlocks.Infrastructure.Http;
using AlvorPay.Modules.Audit.Contracts;
using FastEndpoints;

namespace AlvorPay.Modules.Audit.Infrastructure.Endpoints;

public sealed class ListMerchantAuditEntriesEndpoint(AuditDbContext context, IMerchantNames merchants)
    : Endpoint<ListAuditEntriesRequest, CursorPage<AuditEntryResponse>>
{
    public override void Configure()
    {
        Get("portal/merchants/{merchantId:guid}/audit-entries");
        Permissions(MerchantPermissions.AuditRead);
        Summary(summary => summary.Summary = "List who did what at a merchant, newest first");
    }

    public override async Task HandleAsync(ListAuditEntriesRequest req, CancellationToken ct)
    {
        // Entries have no tenant filter in code, and a query parameter must never replace the path.
        Guid merchantId = Route<Guid>("merchantId");
        req.MerchantId = merchantId;
        List<AuditEntry> rows = await context.ListAsync(req, ct);
        string? name = (await merchants.FindNamesAsync([merchantId], ct)).GetValueOrDefault(merchantId);
        await Send.OkAsync(
            rows.ToPage(
                req.GetPageSize(),
                entry => AuditEntryResponse.From(entry, name, showsAddress: false),
                entry => entry.Id),
            ct);
    }
}
