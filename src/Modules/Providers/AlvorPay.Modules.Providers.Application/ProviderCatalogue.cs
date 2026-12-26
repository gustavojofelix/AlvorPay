namespace AlvorPay.Modules.Providers.Application;

/// <summary>Every provider that AlvorPay has or plans, so that nobody mistakes a plan for a working integration.</summary>
public static class ProviderCatalogue
{
    private const string Missing =
        "Needs an agreement and the provider's official specification. No adapter exists.";

    public static IReadOnlyList<KnownProvider> All { get; } =
    [
        new(
            "MOCK",
            "Mock provider",
            ["MPESA", "EMOLA"],
            ProviderReadiness.SimulationOnly,
            "Simulates results. It is refused in production and where live keys are accepted."),
        new("MPESA", "M-Pesa", ["MPESA"], ProviderReadiness.NotImplemented, Missing),
        new("EMOLA", "e-Mola", ["EMOLA"], ProviderReadiness.NotImplemented, Missing),
        new("CARDS", "Card acquirer", ["VISA", "MASTERCARD"], ProviderReadiness.NotImplemented, Missing),
    ];
}
