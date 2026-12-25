namespace AlvorPay.BuildingBlocks.Domain.Monetary;

/// <summary>A supported ISO 4217 currency and its number of decimal places.</summary>
public sealed record Currency
{
    public static readonly Currency Mzn = new("MZN", 2);

    private static readonly Currency[] Supported = [Mzn];

    private Currency(string code, int decimalPlaces)
    {
        Code = code;
        DecimalPlaces = decimalPlaces;
        MinorUnitsPerMajorUnit = 1;
        for (int i = 0; i < decimalPlaces; i++)
        {
            MinorUnitsPerMajorUnit *= 10;
        }
    }

    public string Code { get; }

    public int DecimalPlaces { get; }

    public long MinorUnitsPerMajorUnit { get; }

    /// <summary>Finds a supported currency. Codes are case-sensitive, as in ISO 4217.</summary>
    public static bool TryFromCode(string? code, out Currency? currency)
    {
        currency = Array.Find(Supported, candidate => candidate.Code == code);
        return currency is not null;
    }

    public override string ToString() => Code;
}
