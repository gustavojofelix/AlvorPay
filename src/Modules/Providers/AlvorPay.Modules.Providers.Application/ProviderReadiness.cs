namespace AlvorPay.Modules.Providers.Application;

public enum ProviderReadiness
{
    /// <summary>For development and tests. It moves no money.</summary>
    SimulationOnly,

    /// <summary>There is no adapter yet, so it can neither be enabled nor routed to.</summary>
    NotImplemented,
}
