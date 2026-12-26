using AlvorPay.BuildingBlocks.Domain.Monetary;
using AlvorPay.BuildingBlocks.Domain.Results;

namespace AlvorPay.Modules.Billing.Domain;

/// <summary>
/// What a merchant pays Alvor for using AlvorPay. Staff enter every amount. The price never changes, so an
/// old invoice can always be explained. For a new price, create a new plan.
/// </summary>
public sealed class Plan
{
    public const int MaxCodeLength = 50;
    public const int MaxNameLength = 100;
    public const int MaxDescriptionLength = 500;

    /// <summary>Far above any real price. It keeps the sums of an invoice within range.</summary>
    public const long MaxAmount = 1_000_000_000_000;

    private Plan(
        Guid id,
        string code,
        string name,
        string? description,
        BillingInterval interval,
        long priceMinorUnits,
        long taxMinorUnits,
        string currencyCode,
        DateTimeOffset createdAt)
    {
        Id = id;
        Code = code;
        Name = name;
        Description = description;
        Interval = interval;
        PriceMinorUnits = priceMinorUnits;
        TaxMinorUnits = taxMinorUnits;
        CurrencyCode = currencyCode;
        CreatedAt = createdAt;
    }

    public Guid Id { get; }

    public string Code { get; }

    public string Name { get; }

    public string? Description { get; }

    public BillingInterval Interval { get; }

    /// <summary>The price of one period without tax.</summary>
    public long PriceMinorUnits { get; }

    /// <summary>The tax of one period. An amount instead of a rate, so that nothing is ever rounded.</summary>
    public long TaxMinorUnits { get; }

    public string CurrencyCode { get; }

    public DateTimeOffset CreatedAt { get; }

    /// <summary>From then on, no new subscription can use it. Existing ones continue.</summary>
    public DateTimeOffset? RetiredAt { get; private set; }

    public static Result<Plan> Create(
        string code,
        string name,
        string? description,
        BillingInterval interval,
        long priceMinorUnits,
        long taxMinorUnits,
        DateTimeOffset now)
    {
        bool isValid = !string.IsNullOrWhiteSpace(code) && code.Length <= MaxCodeLength
            && code.All(letter => char.IsAsciiLetterUpper(letter) || char.IsAsciiDigit(letter) || letter is '_' or '-')
            && !string.IsNullOrWhiteSpace(name) && name.Length <= MaxNameLength
            && !(description?.Length > MaxDescriptionLength)
            && priceMinorUnits is >= 0 and <= MaxAmount
            && taxMinorUnits is >= 0 and <= MaxAmount;
        return isValid
            ? Result.Success(new Plan(
                Guid.CreateVersion7(now),
                code,
                name.Trim(),
                description,
                interval,
                priceMinorUnits,
                taxMinorUnits,
                Currency.Mzn.Code,
                now))
            : Result.Failure<Plan>(BillingErrors.InvalidPlan);
    }

    /// <returns>False when it was retired already.</returns>
    public bool Retire(DateTimeOffset now)
    {
        if (RetiredAt is not null)
        {
            return false;
        }

        RetiredAt = now;
        return true;
    }
}
