using AlvorPay.BuildingBlocks.Contracts;
using AlvorPay.BuildingBlocks.Domain.Results;
using AlvorPay.BuildingBlocks.Infrastructure.Messaging.Outbox;
using AlvorPay.Modules.Billing.Application;
using AlvorPay.Modules.Billing.Domain;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace AlvorPay.Modules.Billing.Infrastructure.Persistence;

internal sealed class BillingStore(BillingDbContext context, Outbox<BillingDbContext> outbox) : IBillingStore
{
    public IOutbox Outbox => outbox;

    public Task<Plan?> FindPlanAsync(Guid planId, CancellationToken cancellationToken) =>
        context.Plans.SingleOrDefaultAsync(plan => plan.Id == planId, cancellationToken);

    public Task<Subscription?> FindSubscriptionAsync(Guid subscriptionId, CancellationToken cancellationToken) =>
        context.Subscriptions.SingleOrDefaultAsync(
            subscription => subscription.Id == subscriptionId, cancellationToken);

    public Task<Subscription?> FindLatestSubscriptionAsync(Guid merchantId, CancellationToken cancellationToken) =>
        context.Subscriptions.Where(subscription => subscription.MerchantId == merchantId)
            .OrderByDescending(subscription => subscription.Id).FirstOrDefaultAsync(cancellationToken);

    public async Task<Subscription?> LockDueSubscriptionAsync(DateOnly today, CancellationToken cancellationToken)
    {
        await context.Database.BeginTransactionAsync(cancellationToken);
        List<Guid> due = await context.Database
            .SqlQuery<Guid>(
                $"""
                SELECT id AS "Value" FROM billing.subscriptions
                WHERE next_period_start <= {today}
                ORDER BY next_period_start
                LIMIT 1
                FOR UPDATE SKIP LOCKED
                """)
            .ToListAsync(cancellationToken);
        return due.Count == 0 ? null : await FindSubscriptionAsync(due[0], cancellationToken);
    }

    public Task<Invoice?> FindInvoiceAsync(Guid invoiceId, CancellationToken cancellationToken) =>
        context.Invoices.AsSplitQuery().Include(invoice => invoice.Lines).Include(invoice => invoice.Events)
            .SingleOrDefaultAsync(invoice => invoice.Id == invoiceId, cancellationToken);

    public async Task<string> TakeInvoiceNumberAsync(int year, CancellationToken cancellationToken)
    {
        if (context.Database.CurrentTransaction is null)
        {
            await context.Database.BeginTransactionAsync(cancellationToken);
        }

        List<int> number = await context.Database
            .SqlQuery<int>(
                $"""
                INSERT INTO billing.invoice_counters AS counter (year, last_number) VALUES ({year}, 1)
                ON CONFLICT (year) DO UPDATE SET last_number = counter.last_number + 1
                RETURNING last_number AS "Value"
                """)
            .ToListAsync(cancellationToken);
        return $"{year:0000}-{number.Single():000000}";
    }

    public void Add(Plan plan) => context.Add(plan);

    public void Add(Subscription subscription) => context.Add(subscription);

    public void Add(Invoice invoice) => context.Add(invoice);

    public async Task<Result> SaveAsync(CancellationToken cancellationToken)
    {
        try
        {
            await context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException)
        {
            return Result.Failure(BillingErrors.ConcurrentChange);
        }
        catch (DbUpdateException exception) when (exception.InnerException is PostgresException
        {
            SqlState: PostgresErrorCodes.UniqueViolation,
        } violation)
        {
            return violation.ConstraintName switch
            {
                PlanConfiguration.CodeIndex => Result.Failure(BillingErrors.PlanCodeTaken),
                SubscriptionConfiguration.ActiveIndex => Result.Failure(BillingErrors.AlreadySubscribed),
                _ => Result.Failure(BillingErrors.ConcurrentChange),
            };
        }

        if (context.Database.CurrentTransaction is { } transaction)
        {
            await transaction.CommitAsync(cancellationToken);
        }

        return Result.Success();
    }
}
