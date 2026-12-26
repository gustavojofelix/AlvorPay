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

    void Add(Refund refund);

    void Add(CheckoutSession session);

    void Add(ProviderCallbackRecord record);

    /// <summary>
    /// Adds up the payments that a merchant created in a period and that did not fail. Until the transaction
    /// ends, no other request can do the same, so that two cannot both use the last of a limit.
    /// </summary>
    Task<long> SumDayForUpdateAsync(
        Guid merchantId,
        DateTimeOffset from,
        DateTimeOffset to,
        CancellationToken cancellationToken);

    /// <summary>
    /// Finds a payment and locks it until the transaction ends. Starts one if necessary. Call it before any
    /// change, because it forgets what was read earlier.
    /// </summary>
    Task<Payment?> LockPaymentAsync(Guid paymentId, CancellationToken cancellationToken);

    /// <summary>The same for the payment that a provider knows by one of our references.</summary>
    Task<Payment?> LockByReferenceAsync(string providerCode, string reference, CancellationToken cancellationToken);

    Task<bool> HasCallbackAsync(string providerCode, string eventId, CancellationToken cancellationToken);

    /// <summary>Locks a checkout session until the transaction ends.</summary>
    /// <returns>The status of each payment that it has.</returns>
    Task<IReadOnlyList<PaymentStatus>> LockSessionAsync(Guid sessionId, CancellationToken cancellationToken);

    Task<Refund?> FindRefundAsync(Guid refundId, CancellationToken cancellationToken);

    /// <summary>Starts a transaction and locks one refund that is due, skipping those locked by other workers.</summary>
    Task<Refund?> LockDueRefundAsync(DateTimeOffset now, CancellationToken cancellationToken);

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
