using AlvorPay.BuildingBlocks.Domain.Monetary;
using AlvorPay.BuildingBlocks.Infrastructure.Persistence;
using AlvorPay.Modules.Payments.Application.Creation;
using AlvorPay.Modules.Payments.Domain;

namespace AlvorPay.Modules.Payments.Infrastructure.Endpoints;

/// <summary>
/// <see cref="OrderRequest.ExpiresInMinutes"/> limits how long the payment may wait to be sent to the
/// provider. It does not limit how long the customer may take afterwards.
/// </summary>
public class CreatePaymentRequest : OrderRequest
{
    /// <summary>MPESA, EMOLA, VISA or MASTERCARD.</summary>
    public string? Method { get; set; }

    /// <summary>The customer's mobile number with the country code and no plus sign, such as 258841234567.</summary>
    public string? CustomerPhoneNumber { get; set; }

    internal CreatePayment ToCommand(Guid merchantId, Guid applicationId, string? traceId)
    {
        BuildingBlocks.Domain.Monetary.Currency.TryFromCode(Currency, out Currency? currency);
        return new CreatePayment(
            merchantId,
            applicationId,
            IdempotencyKey!,
            MerchantReference!,
            new Money(Amount, currency!),
            EnumText.Parse<PaymentMethod>(Method)!.Value,
            CustomerPhoneNumber!,
            traceId)
        {
            Details = ToDetails(),
            TimeToSubmit = GetLifetime(),
        };
    }
}
