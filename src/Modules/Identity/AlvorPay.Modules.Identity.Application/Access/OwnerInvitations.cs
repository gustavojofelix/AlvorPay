using AlvorPay.BuildingBlocks.Domain.Results;
using AlvorPay.Modules.Audit.Contracts;
using AlvorPay.Modules.Identity.Contracts;
using AlvorPay.Modules.Identity.Domain;

namespace AlvorPay.Modules.Identity.Application.Access;

public sealed class OwnerInvitations(InvitationHandler handler) : IOwnerInvitations
{
    public Task<Result<Guid>> InviteAsync(
        Guid merchantId,
        string name,
        string email,
        Guid invitedBy,
        string? ipAddress,
        CancellationToken cancellationToken) => handler.InviteMemberAsync(
            merchantId,
            name,
            email,
            MerchantRole.Owner,
            inviterRole: null,
            Actor.User(invitedBy, ipAddress),
            cancellationToken);
}
