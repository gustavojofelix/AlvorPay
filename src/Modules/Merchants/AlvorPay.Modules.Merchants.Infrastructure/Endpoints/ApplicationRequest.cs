namespace AlvorPay.Modules.Merchants.Infrastructure.Endpoints;

/// <summary>A request that is only about the application in the path.</summary>
public sealed class ApplicationRequest
{
    public Guid ApplicationId { get; set; }
}
