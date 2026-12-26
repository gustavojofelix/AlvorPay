namespace AlvorPay.Modules.Reconciliation.Infrastructure.Endpoints;

public sealed class RequestBatchRequest
{
    /// <summary>The code of a provider that issues statements.</summary>
    public string? Provider { get; set; }

    /// <summary>The Mozambican day to compare.</summary>
    public DateOnly? Day { get; set; }
}
