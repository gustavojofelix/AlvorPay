namespace AlvorPay.IntegrationTests.Support;

/// <summary>A visible result of handling an event. Repeats are allowed so that tests can count them.</summary>
public sealed class Effect
{
    public Guid Id { get; init; } = Guid.CreateVersion7();

    public required Guid EventId { get; init; }

    public required long Amount { get; init; }
}
