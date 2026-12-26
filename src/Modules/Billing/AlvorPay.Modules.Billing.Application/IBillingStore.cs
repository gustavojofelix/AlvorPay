using AlvorPay.BuildingBlocks.Contracts;
using AlvorPay.BuildingBlocks.Domain.Results;
using AlvorPay.Modules.Billing.Domain;

namespace AlvorPay.Modules.Billing.Application;

/// <summary>Stored plans, subscriptions and invoices. One instance serves one unit of work.</summary>
public interface IBillingStore
{
    IOutbox Outbox { get; }

    Task<Plan?> FindPlanAsync(Guid planId, CancellationToken cancellationToken);

    Task<Subscription?> FindSubscriptionAsync(Guid subscriptionId, CancellationToken cancellationToken);

    /// <returns>The latest subscription of a merchant, even if it was cancelled.</returns>
    Task<Subscription?> FindLatestSubscriptionAsync(Guid merchantId, CancellationToken cancellationToken);

    /// <summary>Starts a transaction and locks one subscription whose next period has begun.</summary>
    Task<Subscription?> LockDueSubscriptionAsync(DateOnly today, CancellationToken cancellationToken);

    /// <summary>Finds an invoice with its lines and events.</summary>
    Task<Invoice?> FindInvoiceAsync(Guid invoiceId, CancellationToken cancellationToken);

    /// <summary>
    /// Starts a transaction, unless there is one, and takes the next number of the year. It leaves no gap
    /// when the transaction fails.
    /// </summary>
    Task<string> TakeInvoiceNumberAsync(int year, CancellationToken cancellationToken);

    void Add(Plan plan);

    void Add(Subscription subscription);

    void Add(Invoice invoice);

    /// <summary>Saves everything and commits the transaction, if one was started.</summary>
    Task<Result> SaveAsync(CancellationToken cancellationToken);
}
