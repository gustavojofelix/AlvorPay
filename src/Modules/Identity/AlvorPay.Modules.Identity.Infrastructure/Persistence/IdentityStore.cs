using AlvorPay.BuildingBlocks.Contracts;
using AlvorPay.BuildingBlocks.Domain.Results;
using AlvorPay.BuildingBlocks.Infrastructure.Messaging.Outbox;
using AlvorPay.Modules.Identity.Application;
using AlvorPay.Modules.Identity.Domain;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace AlvorPay.Modules.Identity.Infrastructure.Persistence;

internal sealed class IdentityStore(IdentityDbContext context, Outbox<IdentityDbContext> outbox) : IIdentityStore
{
    public IOutbox Outbox => outbox;

    public Task<User?> FindUserAsync(Guid userId, CancellationToken cancellationToken) =>
        context.Users.Include(user => user.RecoveryCodes.Where(code => code.RetiredAt == null))
            .SingleOrDefaultAsync(user => user.Id == userId, cancellationToken);

    public Task<User?> FindUserByEmailAsync(string email, CancellationToken cancellationToken)
    {
        string normalized = User.NormalizeEmail(email);
        return context.Users.SingleOrDefaultAsync(user => user.NormalizedEmail == normalized, cancellationToken);
    }

    public Task<UserSession?> FindSessionAsync(byte[] tokenHash, CancellationToken cancellationToken) =>
        context.Sessions.SingleOrDefaultAsync(session => session.TokenHash == tokenHash, cancellationToken);

    public Task<UserSession?> FindSessionAsync(Guid sessionId, CancellationToken cancellationToken) =>
        context.Sessions.SingleOrDefaultAsync(session => session.Id == sessionId, cancellationToken);

    public Task<EmailLink?> FindLinkAsync(byte[] tokenHash, CancellationToken cancellationToken) =>
        context.Links.SingleOrDefaultAsync(link => link.TokenHash == tokenHash, cancellationToken);

    public Task<Membership?> FindMembershipAsync(
        Guid userId,
        Guid merchantId,
        CancellationToken cancellationToken) =>
        context.Memberships.SingleOrDefaultAsync(
            membership => membership.UserId == userId
                && membership.MerchantId == merchantId
                && membership.RemovedAt == null,
            cancellationToken);

    public async Task LockAccessAsync(Guid? merchantId, CancellationToken cancellationToken)
    {
        await EnsureTransactionAsync(cancellationToken);
        string lockName = $"identity:access:{merchantId?.ToString() ?? "staff"}";
        await context.Database.ExecuteSqlAsync(
            $"SELECT pg_advisory_xact_lock(hashtextextended({lockName}, 0))", cancellationToken);
    }

    public Task<int> CountOwnersAsync(Guid merchantId, CancellationToken cancellationToken) =>
        context.Memberships.CountAsync(
            membership => membership.MerchantId == merchantId
                && membership.Role == MerchantRole.Owner
                && membership.RemovedAt == null,
            cancellationToken);

    public Task<int> CountActiveAdministratorsAsync(CancellationToken cancellationToken) =>
        context.Users.CountAsync(
            user => user.StaffRole == StaffRole.Administrator && user.DisabledAt == null, cancellationToken);

    public async Task EndSessionsAsync(
        Guid userId,
        Guid? exceptSessionId,
        DateTimeOffset now,
        CancellationToken cancellationToken)
    {
        await EnsureTransactionAsync(cancellationToken);
        await context.Sessions
            .Where(session => session.UserId == userId && session.EndedAt == null && session.Id != exceptSessionId)
            .ExecuteUpdateAsync(
                update => update.SetProperty(session => session.EndedAt, now), cancellationToken);
    }

    public async Task RetireLinksAsync(
        Guid userId,
        LinkPurpose purpose,
        DateTimeOffset now,
        CancellationToken cancellationToken)
    {
        await EnsureTransactionAsync(cancellationToken);
        await context.Links
            .Where(link => link.UserId == userId && link.Purpose == purpose && link.RetiredAt == null)
            .ExecuteUpdateAsync(
                update => update
                    .SetProperty(link => link.RetiredAt, now)
                    .SetProperty(link => link.NextSendAt, (DateTimeOffset?)null),
                cancellationToken);
    }

    public async Task<EmailLink?> LockDueLinkAsync(DateTimeOffset now, CancellationToken cancellationToken)
    {
        await EnsureTransactionAsync(cancellationToken);
        List<Guid> due = await context.Database
            .SqlQuery<Guid>(
                $"""
                SELECT id AS "Value" FROM identity.email_links
                WHERE next_send_at <= {now}
                ORDER BY next_send_at
                LIMIT 1
                FOR UPDATE SKIP LOCKED
                """)
            .ToListAsync(cancellationToken);
        return due.Count == 0
            ? null
            : await context.Links.SingleAsync(link => link.Id == due[0], cancellationToken);
    }

    public void Add(User user) => context.Add(user);

    public void Add(UserSession session) => context.Add(session);

    public void Add(EmailLink link) => context.Add(link);

    public void Add(Membership membership) => context.Add(membership);

    public async Task<Result> SaveAsync(CancellationToken cancellationToken)
    {
        try
        {
            await context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException)
        {
            return Result.Failure(IdentityErrors.ConcurrentChange);
        }
        catch (DbUpdateException exception) when (exception.InnerException is PostgresException
        {
            SqlState: PostgresErrorCodes.UniqueViolation,
            ConstraintName: UserConfiguration.EmailIndex or MembershipConfiguration.ActiveIndex,
        })
        {
            return Result.Failure(IdentityErrors.ConcurrentChange);
        }

        if (context.Database.CurrentTransaction is { } transaction)
        {
            await transaction.CommitAsync(cancellationToken);
        }

        return Result.Success();
    }

    private async Task EnsureTransactionAsync(CancellationToken cancellationToken)
    {
        if (context.Database.CurrentTransaction is null)
        {
            await context.Database.BeginTransactionAsync(cancellationToken);
        }
    }
}
