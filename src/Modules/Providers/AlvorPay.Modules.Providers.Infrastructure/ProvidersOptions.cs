using AlvorPay.Modules.Providers.Infrastructure.Mock;

namespace AlvorPay.Modules.Providers.Infrastructure;

public sealed class ProvidersOptions
{
    public const string SectionName = "Providers";

    /// <summary>Payment method to provider code, such as <c>MPESA</c> to <c>MOCK</c>. An empty code means no provider.</summary>
    public Dictionary<string, string> Routes { get; } = [];

    /// <summary>Enables the mock provider. Refused in production and where live keys are accepted.</summary>
    public bool EnableMock { get; set; }

    public MockOptions Mock { get; } = new();
}
