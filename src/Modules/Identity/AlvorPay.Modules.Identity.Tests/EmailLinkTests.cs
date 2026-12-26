using AlvorPay.Modules.Identity.Domain;
using Xunit;

namespace AlvorPay.Modules.Identity.Tests;

public sealed class EmailLinkTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 1, 8, 0, 0, TimeSpan.Zero);
    private static readonly TimeSpan Lifetime = TimeSpan.FromMinutes(30);

    [Fact]
    public void A_link_works_only_for_its_purpose_until_it_expires_or_is_used()
    {
        EmailLink link = EmailLink.Create(Guid.NewGuid(), LinkPurpose.PasswordReset, Lifetime, Now);
        Assert.True(link.BeginSending([1], Now));

        Assert.True(link.IsUsable(LinkPurpose.PasswordReset, Now));
        Assert.False(link.IsUsable(LinkPurpose.Invitation, Now));
        Assert.False(link.IsUsable(LinkPurpose.PasswordReset, Now + Lifetime));
        link.Retire(Now);
        Assert.False(link.IsUsable(LinkPurpose.PasswordReset, Now));
    }

    [Fact]
    public void Sending_is_given_up_after_a_limited_number_of_attempts()
    {
        EmailLink link = EmailLink.Create(Guid.NewGuid(), LinkPurpose.Invitation, TimeSpan.FromDays(30), Now);
        DateTimeOffset time = Now;
        int attempts = 0;
        while (link.NextSendAt is { } next && attempts < 100)
        {
            time = next > time ? next : time;
            attempts += link.BeginSending([1], time) ? 1 : 0;
        }

        Assert.Equal(EmailLink.MaxSendAttempts, attempts);
    }
}
