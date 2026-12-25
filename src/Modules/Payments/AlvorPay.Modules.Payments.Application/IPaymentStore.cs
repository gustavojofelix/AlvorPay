using AlvorPay.BuildingBlocks.Contracts;
using AlvorPay.Modules.Payments.Application.Creation;
using AlvorPay.Modules.Payments.Domain;

namespace AlvorPay.Modules.Payments.Application;

/// <summary>Stored payments and idempotency keys. One instance serves one unit of work.</summary>
public interface IPaymentStore
{
    IOutbox Outbox { get; }

    /// <summary>
    /// Starts a transaction and reserves an idempotency key in it. The reservation ends with the transaction.
    /// </summary>
    Task<KeyReservation> ReserveKeyAsync(
        Guid applicationId,
        string operation,
        string key,
        DateTimeOffset now,
        CancellationToken cancellationToken);

    void Add(Payment payment);

    void Add(IdempotencyRecord record);

    /// <summary>
    /// Starts a transaction and locks one payment that is due, skipping those locked by other workers.
    /// </summary>
    Task<Payment?> LockDuePaymentAsync(DateTimeOffset now, CancellationToken cancellationToken);

    /// <summary>Finds a payment with its attempts and open reviews.</summary>
    Task<Payment?> FindAsync(Guid paymentId, CancellationToken cancellationToken);

    /// <summary>Finds the payment that an open review belongs to.</summary>
    Task<Payment?> FindByReviewAsync(Guid reviewId, CancellationToken cancellationToken);

    /// <summary>Saves everything and commits the transaction, if one was started.</summary>
    Task<SaveOutcome> SaveAsync(CancellationToken cancellationToken);
}
