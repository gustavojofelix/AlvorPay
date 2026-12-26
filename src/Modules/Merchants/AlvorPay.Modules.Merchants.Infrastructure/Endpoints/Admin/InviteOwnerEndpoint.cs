using AlvorPay.BuildingBlocks.Contracts.Access;
using AlvorPay.BuildingBlocks.Domain.Results;
using AlvorPay.BuildingBlocks.Infrastructure.Authentication;
using AlvorPay.BuildingBlocks.Infrastructure.Http;
using AlvorPay.Modules.Identity.Contracts;
using AlvorPay.Modules.Merchants.Domain;
using AlvorPay.Modules.Merchants.Infrastructure.Persistence;
using FastEndpoints;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace AlvorPay.Modules.Merchants.Infrastructure.Endpoints.Admin;

/// <summary>Staff choose the first owner. Owners invite everyone else.</summary>
public sealed class InviteOwnerEndpoint(MerchantsDbContext context, IOwnerInvitations invitations)
    : Endpoint<InviteOwnerRequest, CreatedResponse>
{
    public override void Configure()
    {
        Post("admin/merchants/{merchantId:guid}/owners");
        Permissions(PlatformPermissions.MerchantsWrite);
        Summary(summary => summary.Summary = "Invite an owner of a merchant");
    }

    public override async Task HandleAsync(InviteOwnerRequest req, CancellationToken ct)
    {
        if (!await context.Merchants.AnyAsync(merchant => merchant.Id == req.MerchantId, ct))
        {
            await Send.ResultAsync(MerchantErrors.MerchantNotFound.ToHttpResult());
            return;
        }

        Result<Guid> result = await invitations.InviteAsync(
            req.MerchantId,
            req.Name ?? string.Empty,
            req.Email ?? string.Empty,
            User.GetUserId(),
            HttpContext.GetClientAddress(),
            ct);
        await Send.ResultAsync(result.IsSuccess
            ? TypedResults.Ok(new CreatedResponse(result.Value))
            : result.Error.ToHttpResult());
    }
}
