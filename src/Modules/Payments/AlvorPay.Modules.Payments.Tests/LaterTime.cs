namespace AlvorPay.Modules.Payments.Tests;

internal sealed class LaterTime(TimeSpan offset) : TimeProvider
{
    public override DateTimeOffset GetUtcNow() => base.GetUtcNow() + offset;
}
