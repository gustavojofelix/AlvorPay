using FastEndpoints;

namespace AlvorPay.Modules.Payments.Infrastructure.Endpoints.Checkout;

public sealed class PayCheckoutRequest
{
    /// <summary>The session.</summary>
    public Guid Id { get; set; }

    [FromHeader("Idempotency-Key")]
    public string? IdempotencyKey { get; set; }

    /// <summary>One of the session's methods.</summary>
    public string? Method { get; set; }

    /// <summary>The customer's mobile number with the country code and no plus sign, such as 258841234567.</summary>
    public string? CustomerPhoneNumber { get; set; }
}
