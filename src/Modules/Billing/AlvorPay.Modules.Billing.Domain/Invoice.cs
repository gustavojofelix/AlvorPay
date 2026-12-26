using AlvorPay.BuildingBlocks.Domain.Monetary;
using AlvorPay.BuildingBlocks.Domain.Results;
using AlvorPay.BuildingBlocks.Domain.Tenancy;

namespace AlvorPay.Modules.Billing.Domain;

/// <summary>
/// What a merchant owes Alvor. A person issues it and confirms the money, so AlvorPay never charges anyone by
/// itself. It is an internal record, not a certified tax document.
/// </summary>
public sealed class Invoice : IMerchantOwned
{
    public const int MaxLines = 100;
    public const int MaxQuantity = 1_000_000;

    /// <summary>Who acts when the billing run writes an invoice.</summary>
    public const string SystemActor = "system";

    private readonly List<InvoiceLine> _lines = [];
    private readonly List<InvoiceEvent> _events = [];

    private Invoice(
        Guid id,
        Guid merchantId,
        Guid? subscriptionId,
        DateOnly periodStart,
        DateOnly periodEnd,
        string currencyCode,
        InvoiceStatus status,
        DateTimeOffset createdAt)
    {
        Id = id;
        MerchantId = merchantId;
        SubscriptionId = subscriptionId;
        PeriodStart = periodStart;
        PeriodEnd = periodEnd;
        CurrencyCode = currencyCode;
        Status = status;
        CreatedAt = createdAt;
    }

    public Guid Id { get; }

    public Guid MerchantId { get; }

    /// <summary>Null for an invoice that staff wrote themselves.</summary>
    public Guid? SubscriptionId { get; }

    public DateOnly PeriodStart { get; }

    /// <summary>The first day after the period.</summary>
    public DateOnly PeriodEnd { get; }

    public string CurrencyCode { get; }

    public InvoiceStatus Status { get; private set; }

    /// <summary>Given when it is issued.</summary>
    public string? Number { get; private set; }

    public DateOnly? DueOn { get; private set; }

    public DateTimeOffset CreatedAt { get; }

    public DateTimeOffset? IssuedAt { get; private set; }

    public long NetMinorUnits { get; private set; }

    public long TaxMinorUnits { get; private set; }

    public long TotalMinorUnits => checked(NetMinorUnits + TaxMinorUnits);

    public IReadOnlyList<InvoiceLine> Lines => _lines;

    public IReadOnlyList<InvoiceEvent> Events => _events;

    public static Result<Invoice> Draft(
        Guid merchantId,
        Guid? subscriptionId,
        DateOnly periodStart,
        DateOnly periodEnd,
        string actor,
        DateTimeOffset now)
    {
        if (periodEnd <= periodStart)
        {
            return Result.Failure<Invoice>(BillingErrors.InvalidPeriod);
        }

        Invoice invoice = new(
            Guid.CreateVersion7(now),
            merchantId,
            subscriptionId,
            periodStart,
            periodEnd,
            Currency.Mzn.Code,
            InvoiceStatus.Draft,
            now);
        invoice.AddEvent(InvoiceStatus.Draft, null, actor, now);
        return Result.Success(invoice);
    }

    public Result AddLine(
        string description,
        int quantity,
        long unitPriceMinorUnits,
        long taxMinorUnits,
        DateTimeOffset now)
    {
        if (Status != InvoiceStatus.Draft)
        {
            return Result.Failure(BillingErrors.InvoiceNotDraft);
        }

        if (string.IsNullOrWhiteSpace(description) || description.Length > InvoiceLine.MaxDescriptionLength
            || quantity is < 1 or > MaxQuantity
            || unitPriceMinorUnits is < 0 or > Plan.MaxAmount
            || taxMinorUnits is < 0 or > Plan.MaxAmount
            || unitPriceMinorUnits * (decimal)quantity > Plan.MaxAmount
            || _lines.Count >= MaxLines)
        {
            return Result.Failure(BillingErrors.InvalidLine);
        }

        InvoiceLine line = new(
            Guid.CreateVersion7(now),
            Id,
            MerchantId,
            _lines.Count + 1,
            description.Trim(),
            quantity,
            unitPriceMinorUnits,
            taxMinorUnits);
        _lines.Add(line);
        NetMinorUnits = checked(NetMinorUnits + line.NetMinorUnits);
        TaxMinorUnits = checked(TaxMinorUnits + line.TaxMinorUnits);
        return Result.Success();
    }

    /// <summary>Checks everything that <see cref="Issue"/> needs, before a number is used up.</summary>
    public Result CanIssue(DateOnly dueOn, DateOnly today)
    {
        if (Status != InvoiceStatus.Draft)
        {
            return Result.Failure(BillingErrors.InvoiceNotDraft);
        }

        return _lines.Count == 0 || dueOn < today
            ? Result.Failure(BillingErrors.InvoiceIncomplete)
            : Result.Success();
    }

    /// <summary>Shows it to the merchant. From now on it cannot change, only be paid or cancelled.</summary>
    public void Issue(string number, DateOnly dueOn, string actor, DateTimeOffset now)
    {
        if (Status != InvoiceStatus.Draft)
        {
            throw new InvalidOperationException($"Invoice {Id} is {Status}.");
        }

        Number = number;
        DueOn = dueOn;
        IssuedAt = now;
        ChangeStatus(InvoiceStatus.Issued, null, actor, now);
    }

    /// <param name="reference">Where the money can be found, such as the bank's reference.</param>
    public Result MarkPaid(string reference, string actor, DateTimeOffset now)
    {
        if (Status != InvoiceStatus.Issued)
        {
            return Result.Failure(BillingErrors.InvoiceNotIssued);
        }

        return Annotate(InvoiceStatus.Paid, reference, actor, now);
    }

    public Result Cancel(string reason, string actor, DateTimeOffset now) =>
        Status is InvoiceStatus.Draft or InvoiceStatus.Issued
            ? Annotate(InvoiceStatus.Void, reason, actor, now)
            : Result.Failure(BillingErrors.InvoiceNotCancellable);

    private Result Annotate(InvoiceStatus to, string note, string actor, DateTimeOffset now)
    {
        if (string.IsNullOrWhiteSpace(note) || note.Length > InvoiceEvent.MaxNoteLength)
        {
            return Result.Failure(BillingErrors.InvalidNote);
        }

        ChangeStatus(to, note.Trim(), actor, now);
        return Result.Success();
    }

    private void ChangeStatus(InvoiceStatus to, string? note, string actor, DateTimeOffset now)
    {
        Status = to;
        AddEvent(to, note, actor, now);
    }

    private void AddEvent(InvoiceStatus to, string? note, string actor, DateTimeOffset now) =>
        _events.Add(new InvoiceEvent(Guid.CreateVersion7(now), Id, MerchantId, to, note, actor, now));
}
