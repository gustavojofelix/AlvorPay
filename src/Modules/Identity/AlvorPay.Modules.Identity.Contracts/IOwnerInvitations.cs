using AlvorPay.BuildingBlocks.Domain.Results;

namespace AlvorPay.Modules.Identity.Contracts;

public interface IOwnerInvitations
{
    /// <summary>Lets Alvor staff choose an owner of a merchant. The caller checks that the merchant exists.</summary>
    /// <param name="merchantId">The merchant.</param>
    /// <param name="name">The person's name.</param>
    /// <param name="email">Where the invitation goes, if the person has no account.</param>
    /// <param name="invitedBy">The staff member, for the audit log.</param>
    /// <param name="ipAddress">Where the request came from, for the audit log.</param>
    /// <param name="cancellationToken">Cancels the invitation.</param>
    /// <returns>The ID of the person.</returns>
    Task<Result<Guid>> InviteAsync(
        Guid merchantId,
        string name,
        string email,
        Guid invitedBy,
        string? ipAddress,
        CancellationToken cancellationToken);
}
