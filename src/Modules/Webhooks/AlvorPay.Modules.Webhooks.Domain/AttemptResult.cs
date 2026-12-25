namespace AlvorPay.Modules.Webhooks.Domain;

/// <summary>What one delivery attempt produced.</summary>
/// <param name="Duration">How long the merchant took.</param>
/// <param name="ResponseStatus">The HTTP status, or null when no response arrived.</param>
/// <param name="ResponseBody">The start of the body of an unsuccessful response.</param>
/// <param name="Error">Why no response arrived, such as <c>TIMEOUT</c>.</param>
public sealed record AttemptResult(
    TimeSpan Duration,
    int? ResponseStatus = null,
    string? ResponseBody = null,
    string? Error = null)
{
    /// <summary>A redirect is not a success, because following it could lead to an internal address.</summary>
    public bool IsSuccess => ResponseStatus is >= 200 and < 300;
}
