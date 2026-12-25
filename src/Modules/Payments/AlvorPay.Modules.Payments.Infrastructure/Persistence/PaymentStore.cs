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
}
