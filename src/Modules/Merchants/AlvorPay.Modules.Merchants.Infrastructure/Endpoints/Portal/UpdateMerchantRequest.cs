namespace AlvorPay.Modules.Merchants.Infrastructure.Endpoints.Portal;

public sealed class UpdateMerchantRequest
{
    public Guid MerchantId { get; set; }

    /// <summary>The name that customers see.</summary>
    public string? Name { get; set; }

    public string? LegalName { get; set; }

    /// <summary>The NUIT, which has nine digits.</summary>
    public string? TaxNumber { get; set; }

    public string? Address { get; set; }

    public string? Website { get; set; }

    public string? ContactName { get; set; }

    public string? ContactEmail { get; set; }

    /// <summary>With the country code and no plus sign, such as 258841234567.</summary>
    public string? ContactPhone { get; set; }
}
