namespace AlvorPay.BuildingBlocks.Infrastructure.Messaging.Inbox;

/// <summary>Records that a consumer has processed a message.</summary>
public sealed class InboxMessage
{
    public required string Consumer { get; init; }

    public required Guid MessageId { get; init; }

    public required DateTimeOffset ProcessedAt { get; init; }
}
