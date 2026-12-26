namespace AlvorPay.Modules.Providers.Infrastructure.Persistence;

/// <summary>What Alvor staff decided about a provider. A provider without a row is on.</summary>
public sealed class ProviderSetting
{
    public required string Code { get; init; }

    public required bool IsEnabled { get; set; }

    /// <summary>Why it is off.</summary>
    public string? Note { get; set; }

    public required DateTimeOffset UpdatedAt { get; set; }
}
