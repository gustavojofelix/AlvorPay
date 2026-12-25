using AlvorPay.BuildingBlocks.Contracts;

namespace AlvorPay.IntegrationTests.Support;

[IntegrationEvent("tests.thing-happened", 1)]
public sealed record ThingHappened : IntegrationEvent
{
    public required long Amount { get; init; }

    public static ThingHappened Create(long amount = 100) => new()
    {
        Id = Guid.CreateVersion7(),
        OccurredAt = DateTimeOffset.UtcNow,
        MerchantId = Guid.CreateVersion7(),
        Amount = amount,
    };
}
