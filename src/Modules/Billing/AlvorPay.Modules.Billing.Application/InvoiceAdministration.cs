using AlvorPay.BuildingBlocks.Domain.Results;
using AlvorPay.BuildingBlocks.Domain.Time;
using AlvorPay.Modules.Audit.Contracts;
using AlvorPay.Modules.Billing.Domain;
using AlvorPay.Modules.Merchants.Contracts;

namespace AlvorPay.Modules.Billing.Application;

/// <summary>What staff do with invoices. Every change is audited.</summary>
public sealed class InvoiceAdministration(
    IBillingStore store,
    IMerchantDirectory merchants,
    TimeProvider timeProvider)
{
    /// <summary>Starts an invoice that belongs to no subscription.</summary>
    public async Task<Result<Invoice>> DraftAsync(
        Guid merchantId,
        DateOnly periodStart,
        DateOnly periodEnd,
        Actor actor,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(actor);
        if (!(await merchants.FindAsync([merchantId], cancellationToken)).ContainsKey(merchantId))
        {
            return Result.Failure<Invoice>(BillingErrors.MerchantNotFound);
        }

        DateTimeOffset now = timeProvider.GetUtcNow();
        Result<Invoice> drafted =
            Invoice.Draft(merchantId, subscriptionId: null, periodStart, periodEnd, actor.Name, now);
        if (!drafted.IsSuccess)
        {
            return drafted;
        }

        store.Add(drafted.Value);
        store.Outbox.Record(actor, "invoice.drafted", "invoice", drafted.Value.Id, merchantId, now);
        Result saved = await store.SaveAsync(cancellationToken);
        return saved.IsSuccess ? drafted : Result.Failure<Invoice>(saved.Error);
    }

    public Task<Result> AddLineAsync(
        Guid invoiceId,
        string description,
        int quantity,
        long unitPriceMinorUnits,
        long taxMinorUnits,
        Actor actor,
        CancellationToken cancellationToken) =>
        ChangeAsync(
            invoiceId,
            "invoice.line-added",
            actor,
            (invoice, now) => invoice.AddLine(description, quantity, unitPriceMinorUnits, taxMinorUnits, now),
            cancellationToken);

    public async Task<Result> IssueAsync(
        Guid invoiceId,
        DateOnly dueOn,
        Actor actor,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(actor);
        if (await store.FindInvoiceAsync(invoiceId, cancellationToken) is not { } invoice)
        {
            return Result.Failure(BillingErrors.InvoiceNotFound);
        }

        DateTimeOffset now = timeProvider.GetUtcNow();
        DateOnly today = MozambicanDay.Of(now);
        Result ready = invoice.CanIssue(dueOn, today);
        if (!ready.IsSuccess)
        {
            return ready;
        }

        string number = await store.TakeInvoiceNumberAsync(today.Year, cancellationToken);
        invoice.Issue(number, dueOn, actor.Name, now);
        store.Outbox.Record(actor, "invoice.issued", "invoice", invoice.Id, invoice.MerchantId, now);
        return await store.SaveAsync(cancellationToken);
    }

    public Task<Result> MarkPaidAsync(
        Guid invoiceId,
        string reference,
        Actor actor,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(actor);
        return ChangeAsync(
            invoiceId,
            "invoice.paid",
            actor,
            (invoice, now) => invoice.MarkPaid(reference, actor.Name, now),
            cancellationToken);
    }

    public Task<Result> CancelAsync(
        Guid invoiceId,
        string reason,
        Actor actor,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(actor);
        return ChangeAsync(
            invoiceId,
            "invoice.cancelled",
            actor,
            (invoice, now) => invoice.Cancel(reason, actor.Name, now),
            cancellationToken);
    }

    private async Task<Result> ChangeAsync(
        Guid invoiceId,
        string action,
        Actor actor,
        Func<Invoice, DateTimeOffset, Result> change,
        CancellationToken cancellationToken)
    {
        if (await store.FindInvoiceAsync(invoiceId, cancellationToken) is not { } invoice)
        {
            return Result.Failure(BillingErrors.InvoiceNotFound);
        }

        DateTimeOffset now = timeProvider.GetUtcNow();
        Result changed = change(invoice, now);
        if (!changed.IsSuccess)
        {
            return changed;
        }

        store.Outbox.Record(actor, action, "invoice", invoice.Id, invoice.MerchantId, now);
        return await store.SaveAsync(cancellationToken);
    }
}
