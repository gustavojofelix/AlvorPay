using System.Globalization;

namespace AlvorPay.BuildingBlocks.Domain.Monetary;

/// <summary>
/// An exact amount in integer minor units (ADR-005). Arithmetic never rounds, throws on
/// overflow and rejects mixed currencies. Zero and negative values are representable;
/// whether they are allowed is a rule of the entity that uses them.
/// </summary>
public sealed record Money
{
    public Money(long minorUnits, Currency currency)
    {
        ArgumentNullException.ThrowIfNull(currency);
        MinorUnits = minorUnits;
        Currency = currency;
    }

    public long MinorUnits { get; }

    public Currency Currency { get; }

    public bool IsPositive => MinorUnits > 0;

    /// <summary>Converts a major-unit amount, refusing any value that would need rounding.</summary>
    /// <exception cref="ArgumentException">The amount has more decimal places than the currency.</exception>
    /// <exception cref="OverflowException">The amount does not fit in a 64-bit integer.</exception>
    public static Money FromMajorUnits(decimal amount, Currency currency)
    {
        ArgumentNullException.ThrowIfNull(currency);
        decimal minorUnits = amount * currency.MinorUnitsPerMajorUnit;
        if (minorUnits != decimal.Truncate(minorUnits))
        {
            throw new ArgumentException(
                $"The amount has more than {currency.DecimalPlaces} decimal places.",
                nameof(amount));
        }

        return new Money(decimal.ToInt64(minorUnits), currency);
    }

    public decimal ToMajorUnits() => (decimal)MinorUnits / Currency.MinorUnitsPerMajorUnit;

    public Money Add(Money other)
    {
        EnsureSameCurrency(other);
        return new Money(checked(MinorUnits + other.MinorUnits), Currency);
    }

    public Money Subtract(Money other)
    {
        EnsureSameCurrency(other);
        return new Money(checked(MinorUnits - other.MinorUnits), Currency);
    }

    public int CompareTo(Money other)
    {
        EnsureSameCurrency(other);
        return MinorUnits.CompareTo(other.MinorUnits);
    }

    public override string ToString() =>
        ToMajorUnits().ToString($"F{Currency.DecimalPlaces}", CultureInfo.InvariantCulture) + " " + Currency.Code;

    private void EnsureSameCurrency(Money other)
    {
        ArgumentNullException.ThrowIfNull(other);
        if (Currency != other.Currency)
        {
            throw new CurrencyMismatchException(Currency, other.Currency);
        }
    }
}
