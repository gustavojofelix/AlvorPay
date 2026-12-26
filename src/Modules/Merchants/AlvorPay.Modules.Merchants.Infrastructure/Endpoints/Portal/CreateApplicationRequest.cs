namespace AlvorPay.Modules.Merchants.Infrastructure.Endpoints.Portal;

public sealed class CreateApplicationRequest
{
    public Guid MerchantId { get; set; }

    public string? Name { get; set; }
}
