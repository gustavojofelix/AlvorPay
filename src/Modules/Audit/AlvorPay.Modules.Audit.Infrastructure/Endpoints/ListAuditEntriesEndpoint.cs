using AlvorPay.BuildingBlocks.Contracts.Access;
using AlvorPay.BuildingBlocks.Infrastructure.Http;
using AlvorPay.Modules.Audit.Contracts;
using FastEndpoints;

namespace AlvorPay.Modules.Audit.Infrastructure.Endpoints;

public sealed class ListAuditEntriesEndpoint(AuditDbContext context, IMerchantNames merchants)
    : Endpoint<ListAuditEntriesRequest, CursorPage<AuditEntryResponse>>
{
    public override void Configure()
    {
        Get("admin/audit-entries");
        Permissions(PlatformPermissions.AuditRead);
        Summary(summary => summary.Summary = "List who did what across AlvorPay, newest first");
    }

    public override async Task HandleAsync(ListAuditEntriesRequest req, CancellationToken ct)
    {
        List<AuditEntry> rows = await context.ListAsync(req, ct);
        IReadOnlyDictionary<Guid, string> names = await merchants.FindNamesAsync(
            [.. rows.Where(entry => entry.MerchantId is not null).Select(entry => entry.MerchantId!.Value).Distinct()],
            ct);
        await Send.OkAsync(
            rows.ToPage(
                req.GetPageSize(),
                entry => AuditEntryResponse.From(
                    entry,
                    entry.MerchantId is { } id ? names.GetValueOrDefault(id) : null,
                    showsAddress: true),
                entry => entry.Id),
            ct);
    }
}
