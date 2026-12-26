using AlvorPay.Modules.Identity.Domain;
using Xunit;

namespace AlvorPay.Modules.Identity.Tests;

public sealed class UserTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 1, 8, 0, 0, TimeSpan.Zero);

    [Fact]
    public void Five_failures_lock_the_account_for_a_while()
    {
        User user = User.Invite("Ana", "ana@example.com", null, Now);
        for (int failure = 1; failure < User.FailuresBeforeLock; failure++)
        {
            user.RecordFailedSignIn(Now);
            Assert.False(user.IsLocked(Now));
        }

        user.RecordFailedSignIn(Now);

        Assert.True(user.IsLocked(Now));
        Assert.False(user.IsLocked(Now + User.LockTime));
    }

    [Fact]
    public void A_correct_sign_in_forgets_earlier_failures()
    {
        User user = User.Invite("Ana", "ana@example.com", null, Now);
        for (int failure = 1; failure < User.FailuresBeforeLock; failure++)
        {
            user.RecordFailedSignIn(Now);
        }

        user.ClearFailedSignIns();
        user.RecordFailedSignIn(Now);

        Assert.False(user.IsLocked(Now));
    }

    [Fact]
    public void Addresses_differ_only_by_their_letters() =>
        Assert.Equal(User.NormalizeEmail(" Ana@Example.com "), User.NormalizeEmail("ana@example.COM"));

    [Fact]
    public void A_recovery_code_works_once()
    {
        User user = User.Invite("Ana", "ana@example.com", null, Now);
        user.SetAuthenticatorKey([1], Now);
        user.EnableTwoFactor([[1, 2], [3, 4]], Now);

        Assert.False(user.UseRecoveryCode([9, 9], Now));
        Assert.True(user.UseRecoveryCode([1, 2], Now));
        Assert.False(user.UseRecoveryCode([1, 2], Now));
        Assert.True(user.UseRecoveryCode([3, 4], Now));
    }
}
