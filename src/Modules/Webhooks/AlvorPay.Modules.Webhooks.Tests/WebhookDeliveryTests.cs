using AlvorPay.Modules.Webhooks.Domain;

namespace AlvorPay.Modules.Webhooks.Tests;

public sealed class WebhookDeliveryTests
{
    private static readonly DateTimeOffset Start = new(2027, 1, 1, 12, 0, 0, TimeSpan.Zero);
    private static readonly TimeSpan Lease = TimeSpan.FromMinutes(1);
    private static readonly AttemptResult Failure = new(TimeSpan.FromMilliseconds(20), 500, "broken");
    private static readonly AttemptResult Success = new(TimeSpan.FromMilliseconds(20), 204);

    private DateTimeOffset _now = Start;

    [Theory]
    [InlineData(0, 27.35)]
    [InlineData(20, 32.82)]
    public void Failures_are_retried_with_growing_delays_and_then_given_up(int extraDelayPercent, double totalHours)
    {
        WebhookDelivery delivery = Create();
        TimeSpan previous = TimeSpan.Zero;
        while (delivery.Status == DeliveryStatus.Pending)
        {
            Fail(delivery, extraDelayPercent);
            if (delivery.NextAttemptAt is { } next)
            {
                Assert.True(next - _now > previous);
                previous = next - _now;
                _now = next;
            }
        }

        Assert.Equal(DeliveryStatus.Dead, delivery.Status);
        Assert.Equal(10, delivery.Attempts.Count);
        Assert.Equal(totalHours, (_now - Start).TotalHours, 0.01);
        Assert.All(delivery.Attempts, attempt => Assert.Equal("broken", attempt.ResponseBody));
    }

    [Theory]
    [InlineData(200, true)]
    [InlineData(299, true)]
    [InlineData(302, false)]
    [InlineData(404, false)]
    [InlineData(null, false)]
    public void Only_a_2xx_answer_counts_as_delivered(int? status, bool isDelivered)
    {
        WebhookDelivery delivery = Create();
        WebhookAttempt attempt = delivery.Begin(true, Lease, _now)!;

        delivery.Record(attempt.Id, new AttemptResult(TimeSpan.Zero, status), 0, _now);

        Assert.Equal(isDelivered ? DeliveryStatus.Delivered : DeliveryStatus.Pending, delivery.Status);
    }

    [Fact]
    public void A_late_success_counts_but_a_late_failure_does_not_disturb_the_newer_attempt()
    {
        WebhookDelivery delivery = Create();
        WebhookAttempt slow = delivery.Begin(true, Lease, _now)!;
        delivery.Begin(true, Lease, _now += Lease);
        DateTimeOffset? next = delivery.NextAttemptAt;

        delivery.Record(slow.Id, Failure, 0, _now);
        Assert.Equal(next, delivery.NextAttemptAt);
        delivery.Record(slow.Id, Success, 0, _now);

        Assert.Equal(DeliveryStatus.Delivered, delivery.Status);
        Assert.Null(delivery.Begin(true, Lease, _now));
    }

    [Fact]
    public void Removing_the_endpoint_cancels_the_delivery()
    {
        WebhookDelivery delivery = Create();

        Assert.Null(delivery.Begin(isEndpointActive: false, Lease, _now));

        Assert.Equal(DeliveryStatus.Cancelled, delivery.Status);
        Assert.Null(delivery.NextAttemptAt);
    }

    [Fact]
    public void Only_a_dead_delivery_can_be_sent_again_and_it_gets_a_full_round()
    {
        WebhookDelivery delivery = Create();
        Assert.Equal(WebhookErrors.DeliveryNotDead, delivery.SendAgain(_now).Error);
        for (int i = 0; i < WebhookDelivery.MaxAttempts; i++)
        {
            Fail(delivery, 0);
        }

        Assert.True(delivery.SendAgain(_now).IsSuccess);
        Fail(delivery, 0);

        Assert.Equal(DeliveryStatus.Pending, delivery.Status);
        Assert.Equal(1, delivery.AttemptCount);
        Assert.Equal(11, delivery.Attempts.Count);
    }

    private static WebhookDelivery Create() => WebhookDelivery.Create(
        WebhookEndpoint.Register(
            Guid.NewGuid(), Guid.NewGuid(), "https://merchant.co.mz/", WebhookEventTypes.Default, Start).Value,
        Guid.NewGuid(), "payment.succeeded", Guid.NewGuid(), refundId: null, "{}", Start);

    private void Fail(WebhookDelivery delivery, int extraDelayPercent) =>
        delivery.Record(delivery.Begin(true, Lease, _now)!.Id, Failure, extraDelayPercent, _now);
}
