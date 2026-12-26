namespace AlvorPay.Modules.Merchants.Infrastructure.Endpoints.Portal;

public sealed class ChangeApplicationStatusRequest
{
    public Guid ApplicationId { get; set; }

    /// <summary>ACTIVE or DISABLED.</summary>
    public string? Status { get; set; }
}
