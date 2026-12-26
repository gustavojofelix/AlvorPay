namespace AlvorPay.Modules.Billing.Infrastructure.Endpoints.Admin;

public sealed class CreatePlanRequest
{
    /// <summary>Capital letters, digits, hyphens and underscores.</summary>
    public string? Code { get; set; }

    public string? Name { get; set; }

    public string? Description { get; set; }

    /// <summary>MONTHLY or YEARLY.</summary>
    public string? Interval { get; set; }

    /// <summary>The price of one period without tax.</summary>
    public long? PriceMinorUnits { get; set; }

    /// <summary>The tax of one period. Required, so that nobody forgets it. Zero means none.</summary>
    public long? TaxMinorUnits { get; set; }
}
