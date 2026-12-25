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
