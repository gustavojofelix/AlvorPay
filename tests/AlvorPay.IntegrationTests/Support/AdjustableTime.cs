namespace AlvorPay.IntegrationTests.Support;

/// <summary>The real time plus an offset that tests can increase.</summary>
public sealed class AdjustableTime : TimeProvider
{
    private TimeSpan _offset;

    public void Advance(TimeSpan duration) => _offset += duration;

    public override DateTimeOffset GetUtcNow() => base.GetUtcNow() + _offset;
}
