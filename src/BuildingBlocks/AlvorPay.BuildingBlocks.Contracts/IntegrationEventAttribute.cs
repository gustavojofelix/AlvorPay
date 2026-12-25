namespace AlvorPay.BuildingBlocks.Contracts;

/// <summary>
/// Gives an event its public name and version, independent of the class name. A breaking change
/// needs a new class with a higher version.
/// </summary>
[AttributeUsage(AttributeTargets.Class, Inherited = false)]
public sealed class IntegrationEventAttribute(string name, int version) : Attribute
{
    public string Name { get; } = name;

    public int Version { get; } = version;
}
