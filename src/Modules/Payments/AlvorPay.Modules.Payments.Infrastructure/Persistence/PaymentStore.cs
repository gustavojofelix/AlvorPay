using AlvorPay.BuildingBlocks.Contracts;
using AlvorPay.BuildingBlocks.Infrastructure.Messaging.Outbox;
using AlvorPay.Modules.Payments.Application;
using AlvorPay.Modules.Payments.Application.Creation;
using AlvorPay.Modules.Payments.Domain;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace AlvorPay.Modules.Payments.Infrastructure.Persistence;

internal sealed class PaymentStore(PaymentsDbContext context, Outbox<PaymentsDbContext> outbox) : IPaymentStore
{
    public IOutbox Outbox => outbox;

    public async Task<KeyReservation> ReserveKeyAsync(
        Guid applicationId,
        string operation,
        string key,
        DateTimeOffset now,
        CancellationToken cancellationToken)
    {
        await context.Database.BeginTransactionAsync(cancellationToken);

        // The lock is released with the transaction, including when the connection is lost.
        string lockName = $"{applicationId}:{operation}:{key}";
        bool isReserved = (await context.Database
            .SqlQuery<bool>($"SELECT pg_try_advisory_xact_lock(hashtextextended({lockName}, 0)) AS \"Value\"")
            .ToListAsync(cancellationToken)).Single();
        if (!isReserved)
        {
            return new KeyReservation(IsBusy: true, Existing: null);
        }

        IQueryable<IdempotencyRecord> records = context.IdempotencyRecords.Where(record =>
            record.ApplicationId == applicationId && record.Operation == operation && record.Key == key);
        await records.Where(record => record.ExpiresAt <= now).ExecuteDeleteAsync(cancellationToken);
        return new KeyReservation(
            IsBusy: false,
            await records.AsNoTracking().SingleOrDefaultAsync(cancellationToken));
    }

    public void Add(Payment payment) => context.Add(payment);

    public void Add(IdempotencyRecord record) => context.Add(record);

    public void Add(Refund refund) => context.Add(refund);

    public void Add(CheckoutSession session) => context.Add(session);

    public void Add(ProviderCallbackRecord record) => context.Add(record);

    public async Task<long> SumDayForUpdateAsync(
        Guid merchantId,
        DateTimeOffset from,
        DateTimeOffset to,
        CancellationToken cancellationToken)
    {
        await EnsureTransactionAsync(cancellationToken);
        string lockName = $"daily-limit:{merchantId}";
        await context.Database.ExecuteSqlAsync(
            $"SELECT pg_advisory_xact_lock(hashtextextended({lockName}, 0))", cancellationToken);
        return await context.Payments
            .Where(payment => payment.MerchantId == merchantId
                && payment.CreatedAt >= from
                && payment.CreatedAt < to
                && payment.Status != PaymentStatus.Failed
                && payment.Status != PaymentStatus.Expired
                && payment.Status != PaymentStatus.Cancelled)
            .SumAsync(payment => payment.AmountMinorUnits, cancellationToken);
    }

    public Task<Payment?> LockPaymentAsync(Guid paymentId, CancellationToken cancellationToken) =>
        LockAsync($"""SELECT id AS "Value" FROM payments.payments WHERE id = {paymentId} FOR UPDATE""", cancellationToken);

    public Task<Payment?> LockByReferenceAsync(
        string providerCode,
        string reference,
        CancellationToken cancellationToken) =>
        LockAsync(
            $"""
            SELECT payment.id AS "Value" FROM payments.payments AS payment
            JOIN payments.payment_attempts AS attempt ON attempt.payment_id = payment.id
            WHERE attempt.reference = {reference} AND payment.provider_code = {providerCode}
            FOR UPDATE OF payment
            """,
            cancellationToken);

    public Task<bool> HasCallbackAsync(string providerCode, string eventId, CancellationToken cancellationToken) =>
        context.ProviderCallbacks.AnyAsync(
            record => record.ProviderCode == providerCode && record.EventId == eventId, cancellationToken);

    public async Task<IReadOnlyList<PaymentStatus>> LockSessionAsync(
        Guid sessionId,
        CancellationToken cancellationToken)
    {
        await EnsureTransactionAsync(cancellationToken);
        await context.Database.ExecuteSqlAsync(
            $"SELECT 1 FROM payments.checkout_sessions WHERE id = {sessionId} FOR UPDATE", cancellationToken);
        return await context.Payments.Where(payment => payment.CheckoutSessionId == sessionId)
            .Select(payment => payment.Status).ToListAsync(cancellationToken);
    }

    public Task<Refund?> FindRefundAsync(Guid refundId, CancellationToken cancellationToken) =>
        context.Refunds.SingleOrDefaultAsync(refund => refund.Id == refundId, cancellationToken);

    public async Task<Refund?> LockDueRefundAsync(DateTimeOffset now, CancellationToken cancellationToken)
    {
        await context.Database.BeginTransactionAsync(cancellationToken);
        List<Guid> due = await context.Database
            .SqlQuery<Guid>(
                $"""
                SELECT id AS "Value" FROM payments.refunds
                WHERE next_action_at <= {now}
                ORDER BY next_action_at
                LIMIT 1
                FOR UPDATE SKIP LOCKED
                """)
            .ToListAsync(cancellationToken);
        return due.Count == 0 ? null : await FindRefundAsync(due[0], cancellationToken);
    }

    public async Task<Payment?> LockDuePaymentAsync(DateTimeOffset now, CancellationToken cancellationToken)
    {
        await context.Database.BeginTransactionAsync(cancellationToken);
        List<Guid> due = await context.Database
            .SqlQuery<Guid>(
                $"""
                SELECT id AS "Value" FROM payments.payments
                WHERE next_action_at <= {now}
                ORDER BY next_action_at
                LIMIT 1
                FOR UPDATE SKIP LOCKED
                """)
            .ToListAsync(cancellationToken);
        return due.Count == 0 ? null : await FindAsync(due[0], cancellationToken);
    }

    public Task<Payment?> FindAsync(Guid paymentId, CancellationToken cancellationToken) =>
        context.Payments
            .Include(payment => payment.Attempts)
            .Include(payment => payment.Reviews.Where(review => review.ClosedAt == null))
            .AsSplitQuery()
            .SingleOrDefaultAsync(payment => payment.Id == paymentId, cancellationToken);

    public async Task<Payment?> FindByReviewAsync(Guid reviewId, CancellationToken cancellationToken)
    {
        PaymentReview? review = await context.Reviews.AsNoTracking()
            .SingleOrDefaultAsync(row => row.Id == reviewId && row.ClosedAt == null, cancellationToken);
        return review is null ? null : await FindAsync(review.PaymentId, cancellationToken);
    }

    public async Task<SaveOutcome> SaveAsync(CancellationToken cancellationToken)
    {
        try
        {
            await context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException)
        {
            return SaveOutcome.ChangedByAnother;
        }
        catch (DbUpdateException exception) when (exception.InnerException is PostgresException
        {
            SqlState: PostgresErrorCodes.UniqueViolation,
            ConstraintName: PaymentConfiguration.ProviderReferenceIndex,
        })
        {
            return SaveOutcome.DuplicateProviderReference;
        }

        if (context.Database.CurrentTransaction is { } transaction)
        {
            await transaction.CommitAsync(cancellationToken);
        }

        return SaveOutcome.Saved;
    }

    private async Task<Payment?> LockAsync(FormattableString query, CancellationToken cancellationToken)
    {
        await EnsureTransactionAsync(cancellationToken);
        List<Guid> found = await context.Database.SqlQuery<Guid>(query).ToListAsync(cancellationToken);

        // What was read before the lock may be out of date, and EF Core would keep it.
        context.ChangeTracker.Clear();
        return found.Count == 0 ? null : await FindAsync(found[0], cancellationToken);
    }

    private async Task EnsureTransactionAsync(CancellationToken cancellationToken)
    {
        if (context.Database.CurrentTransaction is null)
        {
            await context.Database.BeginTransactionAsync(cancellationToken);
        }
    }
}
