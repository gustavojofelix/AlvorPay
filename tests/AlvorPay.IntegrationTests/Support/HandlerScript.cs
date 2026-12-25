namespace AlvorPay.IntegrationTests.Support;

/// <summary>Counts handler calls and decides whether each one fails.</summary>
public sealed class HandlerScript
{
    private int _calls;

    public int Calls => Volatile.Read(ref _calls);

    /// <summary>Receives the call number, starting at 1, and returns the exception to throw.</summary>
    public Func<int, Exception?> Failure { get; set; } = _ => null;

    public Exception? NextFailure() => Failure(Interlocked.Increment(ref _calls));
}
