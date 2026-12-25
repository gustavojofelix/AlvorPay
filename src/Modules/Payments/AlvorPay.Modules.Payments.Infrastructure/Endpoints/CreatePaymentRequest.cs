using FastEndpoints;

namespace AlvorPay.Modules.Payments.Infrastructure.Endpoints;

public sealed class CreatePaymentRequest
{
    /// <summary>A unique value for this payment. Reuse it only to repeat the same request.</summary>
    [FromHeader("Idempotency-Key")]
    public string? IdempotencyKey { get; set; }

    /// <summary>Your own reference, such as an order number.</summary>
    public string? MerchantReference { get; set; }

    /// <summary>The amount in minor units: 15000 means 150.00 MZN.</summary>
    public long Amount { get; set; }

    /// <summary>The currency code. Only MZN is supported.</summary>
    public string? Currency { get; set; }

    /// <summary>MPESA, EMOLA, VISA or MASTERCARD.</summary>
    public string? Method { get; set; }

    /// <summary>The customer's mobile number with the country code and no plus sign, such as 258841234567.</summary>
    public string? CustomerPhoneNumber { get; set; }
}
