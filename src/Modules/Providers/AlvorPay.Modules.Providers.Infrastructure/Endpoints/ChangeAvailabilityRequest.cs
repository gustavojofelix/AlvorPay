namespace AlvorPay.Modules.Providers.Infrastructure.Endpoints;

public sealed class ChangeAvailabilityRequest
{
    public string Code { get; set; } = string.Empty;

    /// <summary>Required, so that leaving it out never means "no".</summary>
    public bool? IsEnabled { get; set; }

    /// <summary>Why it is turned off. Required for that.</summary>
    public string? Note { get; set; }
}
