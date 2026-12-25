using AlvorPay.BuildingBlocks.Contracts;

namespace AlvorPay.IntegrationTests.Support;

/// <summary>Saves its effect before any scripted failure, so tests can prove that it is rolled back.</summary>
public sealed class ThingHappenedHandler(TestDbContext context, HandlerScript script)
    : IIntegrationEventHandler<ThingHappened>
{
    public async Task HandleAsync(ThingHappened integrationEvent, CancellationToken cancellationToken)
    {
        context.Effects.Add(new Effect { EventId = integrationEvent.Id, Amount = integrationEvent.Amount });
        await context.SaveChangesAsync(cancellationToken);
        if (script.NextFailure() is { } failure)
        {
            throw failure;
        }
    }
}
