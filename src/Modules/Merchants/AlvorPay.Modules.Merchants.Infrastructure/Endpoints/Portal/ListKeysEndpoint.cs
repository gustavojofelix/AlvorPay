using AlvorPay.BuildingBlocks.Contracts.Access;
using AlvorPay.BuildingBlocks.Infrastructure.Persistence;
using AlvorPay.Modules.Merchants.Domain;
using AlvorPay.Modules.Merchants.Infrastructure.Persistence;
using FastEndpoints;
using Microsoft.EntityFrameworkCore;

namespace AlvorPay.Modules.Merchants.Infrastructure.Endpoints.Portal;

public sealed class ListKeysEndpoint(MerchantsDbContext context)
    : Endpoint<ApplicationRequest, IReadOnlyList<KeyResponse>>
{
    private const int MaxKeys = 100;

    public override void Configure()
    {
        Get("portal/merchants/{merchantId:guid}/applications/{applicationId:guid}/keys");
        Permissions(MerchantPermissions.CredentialsRead);
        Summary(summary => summary.Summary = "List the API keys of an application, without their secrets");
    }

    public override async Task HandleAsync(ApplicationRequest req, CancellationToken ct)
    {
        List<ApiCredential> rows = await context.Credentials.AsNoTracking()
            .Where(credential => credential.ApplicationId == req.ApplicationId)
            .OrderByDescending(credential => credential.Id)
            .Take(MaxKeys)
            .ToListAsync(ct);
        await Send.OkAsync(
            [
                .. rows.Select(key => new KeyResponse(
                    key.Id, key.KeyId, key.Environment.ToText(), key.Scopes, key.CreatedAt, key.LastUsedAt, key.RevokedAt)),
            ],
            ct);
    }
}
