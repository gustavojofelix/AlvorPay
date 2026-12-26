namespace AlvorPay.Modules.Merchants.Infrastructure.Endpoints.Portal;

public sealed class UpdateApplicationRequest
{
    public Guid ApplicationId { get; set; }

    public string? Name { get; set; }

    public string? Description { get; set; }

    /// <summary>The only methods it may use. Empty allows every method of the merchant.</summary>
    public IReadOnlyList<string>? PaymentMethods { get; set; }
}
