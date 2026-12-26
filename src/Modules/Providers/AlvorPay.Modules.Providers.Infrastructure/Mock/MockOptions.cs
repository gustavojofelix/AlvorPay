namespace AlvorPay.Modules.Providers.Infrastructure.Mock;

public sealed class MockOptions
{
    /// <summary>
    /// Where the mock sends its callbacks, such as <c>http://localhost:5080/api/v1/provider-callbacks/MOCK</c>.
    /// Without it, results are found by status queries only.
    /// </summary>
    public string CallbackUrl { get; set; } = string.Empty;

    /// <summary>Signs callbacks. The API and the worker need the same value. Without it, none is accepted.</summary>
    public string CallbackSecret { get; set; } = string.Empty;

    /// <summary>How long the simulated customer takes.</summary>
    public TimeSpan CallbackDelay { get; set; } = TimeSpan.FromSeconds(3);
}
