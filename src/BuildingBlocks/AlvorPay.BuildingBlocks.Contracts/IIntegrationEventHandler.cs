namespace AlvorPay.BuildingBlocks.Contracts;

/// <summary>
/// Handles an event inside a database transaction that also records the event as processed.
/// Changes made through the module's context are saved exactly once. Calls to external systems are
/// not covered by that transaction, so they need their own protection against repeats.
/// </summary>
public interface IIntegrationEventHandler<in TEvent>
    where TEvent : IntegrationEvent
{
    Task HandleAsync(TEvent integrationEvent, CancellationToken cancellationToken);
}
