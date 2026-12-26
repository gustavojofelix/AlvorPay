using AlvorPay.BuildingBlocks.Contracts;
using AlvorPay.Modules.Payments.Application;
using AlvorPay.Modules.Payments.Application.Creation;
using AlvorPay.Modules.Payments.Domain;

namespace AlvorPay.Modules.Payments.Tests;

/// <summary>Holds payments and keys in memory. Locks and transactions are covered by the integration tests.</summary>
internal sealed class FakePaymentStore : IPaymentStore, IOutbox
{
    public List<IntegrationEvent> Events { get; } = [];

    public IOutbox Outbox => this;

    public List<Payment> Payments { get; } = [];

    public List<IdempotencyRecord> Records { get; } = [];

    public List<Refund> Refunds { get; } = [];

    public List<CheckoutSession> Sessions { get; } = [];

    public List<ProviderCallbackRecord> Callbacks { get; } = [];

    public bool IsBusy { get; set; }

    public int Saves { get; private set; }

    public Task<KeyReservation> ReserveKeyAsync(
        Guid applicationId,
        string operation,
        string key,
        DateTimeOffset now,
        CancellationToken cancellationToken) =>
        Task.FromResult(new KeyReservation(IsBusy, IsBusy ? null : Records.Find(record => record.Key == key)));

    public void Add(IntegrationEvent integrationEvent) => Events.Add(integrationEvent);

    public void Add(Payment payment) => Payments.Add(payment);

    public void Add(IdempotencyRecord record) => Records.Add(record);

    public void Add(Refund refund) => Refunds.Add(refund);

    public void Add(CheckoutSession session) => Sessions.Add(session);

    public void Add(ProviderCallbackRecord record) => Callbacks.Add(record);

    public Task<long> SumDayForUpdateAsync(
        Guid merchantId,
        DateTimeOffset from,
        DateTimeOffset to,
        CancellationToken cancellationToken) => Task.FromResult(Payments
            .Where(payment => payment.CreatedAt >= from && payment.CreatedAt < to)
            .Sum(payment => payment.AmountMinorUnits));

    public Task<Payment?> LockPaymentAsync(Guid paymentId, CancellationToken cancellationToken) =>
        FindAsync(paymentId, cancellationToken);

    public Task<Payment?> LockByReferenceAsync(
        string providerCode,
        string reference,
        CancellationToken cancellationToken) => Task.FromResult(Payments.Find(payment =>
            payment.ProviderCode == providerCode && payment.Attempts.Any(attempt => attempt.Reference == reference)));

    public Task<bool> HasCallbackAsync(string providerCode, string eventId, CancellationToken cancellationToken) =>
        Task.FromResult(Callbacks.Exists(record => record.EventId == eventId));

    public Task<IReadOnlyList<PaymentStatus>> LockSessionAsync(Guid sessionId, CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<PaymentStatus>>(
            [.. Payments.Where(payment => payment.CheckoutSessionId == sessionId).Select(payment => payment.Status)]);

    public Task<Refund?> FindRefundAsync(Guid refundId, CancellationToken cancellationToken) =>
        Task.FromResult(Refunds.Find(refund => refund.Id == refundId));

    public Task<Refund?> LockDueRefundAsync(DateTimeOffset now, CancellationToken cancellationToken) =>
        Task.FromResult(Refunds.Find(refund => refund.NextActionAt <= now));

    public Task<Payment?> LockDuePaymentAsync(DateTimeOffset now, CancellationToken cancellationToken) =>
        Task.FromResult(Payments.Find(payment => payment.NextActionAt <= now));

    public Task<Payment?> FindAsync(Guid paymentId, CancellationToken cancellationToken) =>
        Task.FromResult(Payments.Find(payment => payment.Id == paymentId));

    public Task<Payment?> FindByReviewAsync(Guid reviewId, CancellationToken cancellationToken) =>
        Task.FromResult(Payments.Find(payment => payment.Reviews.Any(review => review.Id == reviewId)));

    public Task<SaveOutcome> SaveAsync(CancellationToken cancellationToken)
    {
        Saves++;
        return Task.FromResult(SaveOutcome.Saved);
    }
}
