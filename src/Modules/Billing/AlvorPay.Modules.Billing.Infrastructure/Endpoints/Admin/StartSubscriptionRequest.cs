namespace AlvorPay.Modules.Billing.Infrastructure.Endpoints.Admin;

public sealed class StartSubscriptionRequest
{
    public Guid MerchantId { get; set; }

    public Guid PlanId { get; set; }

    /// <summary>The first day of the first period, in Mozambican time.</summary>
    public DateOnly? StartsOn { get; set; }
}
