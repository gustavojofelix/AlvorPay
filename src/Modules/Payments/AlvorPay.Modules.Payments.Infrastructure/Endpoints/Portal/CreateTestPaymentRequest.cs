namespace AlvorPay.Modules.Payments.Infrastructure.Endpoints.Portal;

public sealed class CreateTestPaymentRequest : CreatePaymentRequest
{
    public Guid MerchantId { get; set; }

    /// <summary>The application that the payment belongs to.</summary>
    public Guid ApplicationId { get; set; }
}
