using System.Collections.Concurrent;
using System.Reflection;
using AlvorPay.BuildingBlocks.Contracts;

namespace AlvorPay.BuildingBlocks.Infrastructure.Messaging;

/// <summary>The public name and version of an event type.</summary>
public sealed record EventDescriptor(string Name, int Version)
{
    private static readonly ConcurrentDictionary<Type, EventDescriptor> Cache = new();

    public string RoutingKey => BuildRoutingKey(Name, Version);

    public static string BuildRoutingKey(string name, int version) => $"{name}.v{version}";

    public static EventDescriptor For(Type eventType) => Cache.GetOrAdd(eventType, static type =>
    {
        IntegrationEventAttribute attribute = type.GetCustomAttribute<IntegrationEventAttribute>()
            ?? throw new InvalidOperationException($"{type.Name} needs an [IntegrationEvent] attribute.");
        return new EventDescriptor(attribute.Name, attribute.Version);
    });
}
