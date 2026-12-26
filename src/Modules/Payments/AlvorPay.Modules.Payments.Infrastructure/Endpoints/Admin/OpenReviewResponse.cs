namespace AlvorPay.Modules.Payments.Infrastructure.Endpoints.Admin;

public sealed record OpenReviewResponse : ReviewResponse
{
    public OpenReviewResponse(ReviewResponse review, MonitoredPayment payment)
        : base(review) => Payment = payment;

    public MonitoredPayment Payment { get; }
}
