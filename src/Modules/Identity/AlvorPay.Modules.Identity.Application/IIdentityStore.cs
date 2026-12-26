using AlvorPay.BuildingBlocks.Contracts;
using AlvorPay.BuildingBlocks.Domain.Results;
using AlvorPay.Modules.Identity.Domain;

namespace AlvorPay.Modules.Identity.Application;

public interface IIdentityStore
{
    IOutbox Outbox { get; }

    Task<User?> FindUserAsync(Guid userId, CancellationToken cancellationToken);

    Task<User?> FindUserByEmailAsync(string email, CancellationToken cancellationToken);

    Task<UserSession?> FindSessionAsync(byte[] tokenHash, CancellationToken cancellationToken);

    Task<UserSession?> FindSessionAsync(Guid sessionId, CancellationToken cancellationToken);

    Task<EmailLink?> FindLinkAsync(byte[] tokenHash, CancellationToken cancellationToken);

    Task<Membership?> FindMembershipAsync(Guid userId, Guid merchantId, CancellationToken cancellationToken);

    /// <summary>Makes other changes to the access of this merchant, or of staff, wait until this one is saved.</summary>
    Task LockAccessAsync(Guid? merchantId, CancellationToken cancellationToken);

    Task<int> CountOwnersAsync(Guid merchantId, CancellationToken cancellationToken);

    Task<int> CountActiveAdministratorsAsync(CancellationToken cancellationToken);

    /// <summary>Ends every open session of a user, except one if given.</summary>
    Task EndSessionsAsync(Guid userId, Guid? exceptSessionId, DateTimeOffset now, CancellationToken cancellationToken);

    /// <summary>Makes earlier links of the same kind useless.</summary>
    Task RetireLinksAsync(Guid userId, LinkPurpose purpose, DateTimeOffset now, CancellationToken cancellationToken);

    /// <summary>Claims one link whose email is due. Other workers skip it until the save.</summary>
    Task<EmailLink?> LockDueLinkAsync(DateTimeOffset now, CancellationToken cancellationToken);

    void Add(User user);

    void Add(UserSession session);

    void Add(EmailLink link);

    void Add(Membership membership);

    Task<Result> SaveAsync(CancellationToken cancellationToken);
}
