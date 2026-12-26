using AlvorPay.Modules.Identity.Domain;
using Xunit;

namespace AlvorPay.Modules.Identity.Tests;

public sealed class UserSessionTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 1, 8, 0, 0, TimeSpan.Zero);

    [Fact]
    public void A_session_without_the_second_factor_ends_soon()
    {
        UserSession session = UserSession.Start(Guid.NewGuid(), [1], Now);

        Assert.True(session.IsOpen(Now));
        Assert.False(session.IsOpen(Now + UserSession.SecondFactorLimit));
    }

    [Fact]
    public void An_unused_session_ends()
    {
        UserSession session = Complete();

        Assert.True(session.IsOpen(Now + UserSession.IdleLimit - TimeSpan.FromSeconds(1)));
        Assert.False(session.IsOpen(Now + UserSession.IdleLimit));
    }

    [Fact]
    public void Even_a_busy_session_ends_after_the_total_limit()
    {
        UserSession session = Complete();
        for (DateTimeOffset time = Now; time < Now + UserSession.TotalLimit; time += TimeSpan.FromMinutes(10))
        {
            Assert.True(session.IsOpen(time));
            session.Touch(time);
        }

        Assert.False(session.IsOpen(Now + UserSession.TotalLimit));
    }

    [Fact]
    public void Signing_out_ends_it_at_once()
    {
        UserSession session = Complete();
        session.End(Now);

        Assert.False(session.IsOpen(Now));
    }

    [Fact]
    public void Confirming_replaces_the_token()
    {
        UserSession session = Complete();

        Assert.Equal([2], session.TokenHash);
        Assert.Throws<InvalidOperationException>(() => session.ConfirmSecondFactor([3], Now));
    }

    private static UserSession Complete()
    {
        UserSession session = UserSession.Start(Guid.NewGuid(), [1], Now);
        session.ConfirmSecondFactor([2], Now);
        return session;
    }
}
