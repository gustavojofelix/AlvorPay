namespace AlvorPay.Modules.Payments.Infrastructure.Endpoints.Portal;

public sealed class PaymentReportRequest
{
    public Guid MerchantId { get; set; }

    /// <summary>The first day, in Mozambican time.</summary>
    public DateOnly From { get; set; }

    /// <summary>The last day, in Mozambican time.</summary>
    public DateOnly To { get; set; }

    public Guid? ApplicationId { get; set; }
}
