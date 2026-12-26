namespace AlvorPay.Modules.Merchants.Domain;

/// <summary>Business and contact details. All are optional until the merchant asks to be verified.</summary>
/// <param name="LegalName">The registered name of the business.</param>
/// <param name="TaxNumber">The Mozambican NUIT, which has nine digits.</param>
/// <param name="Address">Where the business is.</param>
/// <param name="Website">Its public address, with https.</param>
/// <param name="ContactName">The person Alvor talks to. Personal data.</param>
/// <param name="ContactEmail">Personal data.</param>
/// <param name="ContactPhone">Personal data.</param>
public sealed record MerchantProfile(
    string? LegalName = null,
    string? TaxNumber = null,
    string? Address = null,
    string? Website = null,
    string? ContactName = null,
    string? ContactEmail = null,
    string? ContactPhone = null)
{
    public const int MaxNameLength = 200;
    public const int MaxAddressLength = 500;
    public const int MaxEmailLength = 254;

    /// <summary>What Alvor needs to know who the merchant is and how to reach them.</summary>
    public bool IsComplete =>
        LegalName is not null && TaxNumber is not null && Address is not null
        && ContactName is not null && ContactEmail is not null && ContactPhone is not null;
}
