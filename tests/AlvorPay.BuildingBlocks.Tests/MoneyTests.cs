using AlvorPay.BuildingBlocks.Domain.Monetary;

namespace AlvorPay.BuildingBlocks.Tests;

public sealed class MoneyTests
{
    [Theory]
    [InlineData("150.00", 15000)]
    [InlineData("0.01", 1)]
    [InlineData("10.5", 1050)]
    [InlineData("10.5000", 1050)]
    [InlineData("-3.25", -325)]
    [InlineData("0", 0)]
    public void Major_units_convert_exactly(string amount, long expected)
    {
        Money money = Money.FromMajorUnits(Parse(amount), Currency.Mzn);

        Assert.Equal(expected, money.MinorUnits);
        Assert.Equal(Parse(amount), money.ToMajorUnits());
    }

    [Theory]
    [InlineData("10.005")]
    [InlineData("0.001")]
    public void An_amount_that_needs_rounding_is_refused(string amount) =>
        Assert.Throws<ArgumentException>(() => Money.FromMajorUnits(Parse(amount), Currency.Mzn));

    [Fact]
    public void An_amount_beyond_the_range_is_refused() =>
        Assert.Throws<OverflowException>(() => Money.FromMajorUnits(1_000_000_000_000_000_000m, Currency.Mzn));

    [Fact]
    public void Arithmetic_is_exact()
    {
        Money money = new(10, Currency.Mzn);

        Assert.Equal(new Money(30, Currency.Mzn), money.Add(new Money(20, Currency.Mzn)));
        Assert.Equal(new Money(-10, Currency.Mzn), money.Subtract(new Money(20, Currency.Mzn)));
        Assert.True(money.CompareTo(new Money(20, Currency.Mzn)) < 0);
    }

    [Fact]
    public void Arithmetic_overflow_throws()
    {
        Assert.Throws<OverflowException>(() =>
            new Money(long.MaxValue, Currency.Mzn).Add(new Money(1, Currency.Mzn)));
        Assert.Throws<OverflowException>(() =>
            new Money(long.MinValue, Currency.Mzn).Subtract(new Money(1, Currency.Mzn)));
    }

    [Theory]
    [InlineData(1, true)]
    [InlineData(0, false)]
    [InlineData(-1, false)]
    public void Only_amounts_above_zero_are_positive(long minorUnits, bool expected) =>
        Assert.Equal(expected, new Money(minorUnits, Currency.Mzn).IsPositive);

    [Fact]
    public void Text_uses_a_fixed_format() =>
        Assert.Equal("1234.50 MZN", new Money(123450, Currency.Mzn).ToString());

    [Theory]
    [InlineData("MZN", true)]
    [InlineData("mzn", false)]
    [InlineData("USD", false)]
    [InlineData("", false)]
    [InlineData(null, false)]
    public void Only_supported_currency_codes_are_found(string? code, bool expected)
    {
        Assert.Equal(expected, Currency.TryFromCode(code, out Currency? currency));
        Assert.Equal(expected, currency is not null);
    }

    private static decimal Parse(string amount) =>
        decimal.Parse(amount, System.Globalization.CultureInfo.InvariantCulture);
}
