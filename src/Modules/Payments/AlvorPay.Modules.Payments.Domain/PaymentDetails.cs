namespace AlvorPay.Modules.Payments.Domain;

/// <summary>What a merchant may add to a payment. AlvorPay stores and returns it, and never acts on it.</summary>
/// <param name="Description">What the customer pays for.</param>
/// <param name="CustomerName">Personal data.</param>
/// <param name="CustomerEmail">Personal data.</param>
/// <param name="ReturnUrl">Where the customer goes after paying.</param>
/// <param name="CancelUrl">Where the customer goes after giving up.</param>
/// <param name="Metadata">The merchant's own keys and values, as a JSON object.</param>
public sealed record PaymentDetails(
    string? Description = null,
    string? CustomerName = null,
    string? CustomerEmail = null,
    string? ReturnUrl = null,
    string? CancelUrl = null,
    string? Metadata = null)
{
    public const int MaxDescriptionLength = 200;
    public const int MaxNameLength = 200;
    public const int MaxEmailLength = 254;
    public const int MaxUrlLength = 1000;

    /// <summary>Leaves out personal data, in case the details are logged by mistake.</summary>
    public override string ToString() => "Payment details";
}
