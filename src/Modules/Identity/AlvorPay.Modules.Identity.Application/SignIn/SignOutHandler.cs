using AlvorPay.BuildingBlocks.Domain.Results;
using AlvorPay.Modules.Audit.Contracts;
using AlvorPay.Modules.Identity.Domain;

namespace AlvorPay.Modules.Identity.Application.SignIn;

public sealed class SignOutHandler(IIdentityStore store, TimeProvider timeProvider)
{
    public async Task<Result> HandleAsync(Guid sessionId, string? ipAddress, CancellationToken cancellationToken)
    {
        UserSession? session = await store.FindSessionAsync(sessionId, cancellationToken);
        if (session is null)
        {
            return Result.Success();
        }

        DateTimeOffset now = timeProvider.GetUtcNow();
        session.End(now);
        store.Outbox.Record(
            Actor.User(session.UserId, ipAddress), "user.signed-out", "user", session.UserId, null, now);
        return await store.SaveAsync(cancellationToken);
    }
}
