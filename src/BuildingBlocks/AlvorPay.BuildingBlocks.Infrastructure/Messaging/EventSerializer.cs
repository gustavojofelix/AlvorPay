using System.Text.Json;
using AlvorPay.BuildingBlocks.Contracts;

namespace AlvorPay.BuildingBlocks.Infrastructure.Messaging;

internal static class EventSerializer
{
    private static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web);

    public static string Serialize(IntegrationEvent integrationEvent) =>
        JsonSerializer.Serialize(integrationEvent, integrationEvent.GetType(), Options);

    /// <exception cref="PermanentMessageException">The body is not a valid event of this type.</exception>
    public static TEvent Deserialize<TEvent>(ReadOnlySpan<byte> body)
        where TEvent : IntegrationEvent
    {
        TEvent? integrationEvent;
        try
        {
            integrationEvent = JsonSerializer.Deserialize<TEvent>(body, Options);
        }
        catch (JsonException exception)
        {
            throw new PermanentMessageException("The message body is not a valid event.", exception);
        }

        if (integrationEvent is null || integrationEvent.Id == Guid.Empty)
        {
            throw new PermanentMessageException("The message has no event ID.");
        }

        return integrationEvent;
    }
}
