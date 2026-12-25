namespace AlvorPay.BuildingBlocks.Contracts;

/// <summary>Queues events to be saved, then published, with the current unit of work.</summary>
public interface IOutbox
{
    /// <summary>Adds the event. It is stored only when the unit of work is saved.</summary>
    void Add(IntegrationEvent integrationEvent);
}
