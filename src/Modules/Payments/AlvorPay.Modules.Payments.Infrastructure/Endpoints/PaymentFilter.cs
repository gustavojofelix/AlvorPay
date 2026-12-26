using AlvorPay.BuildingBlocks.Infrastructure.Http;

namespace AlvorPay.Modules.Payments.Infrastructure.Endpoints;

/// <summary>Chooses payments. Every part is optional.</summary>
public abstract class PaymentFilter : PageRequest
{
    /// <summary>The whole reference of the merchant.</summary>
    public string? MerchantReference { get; set; }

    /// <summary>Such as SUCCEEDED.</summary>
    public string? Status { get; set; }

    /// <summary>MPESA, EMOLA, VISA or MASTERCARD.</summary>
    public string? Method { get; set; }

    /// <summary>The first day, in Mozambican time.</summary>
    public DateOnly? From { get; set; }

    /// <summary>The last day, in Mozambican time.</summary>
    public DateOnly? To { get; set; }
}
