namespace AlvorPay.Modules.Payments.Infrastructure.Endpoints.Checkout;

/// <summary>
/// <see cref="OrderRequest.ExpiresInMinutes"/> limits when the customer can start to pay. The default is one hour.
/// </summary>
public sealed class CreateCheckoutSessionRequest : OrderRequest
{
    /// <summary>The methods to offer. Every method that your application may use, if you leave it out.</summary>
    public IReadOnlyList<string>? Methods { get; set; }
}
