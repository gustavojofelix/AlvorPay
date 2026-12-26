namespace AlvorPay.Modules.Reconciliation.Infrastructure.Endpoints;

public sealed class ReconciliationReportRequest
{
    /// <summary>The first day, in Mozambican time.</summary>
    public DateOnly From { get; set; }

    /// <summary>The last day, in Mozambican time.</summary>
    public DateOnly To { get; set; }

    public string? Provider { get; set; }
}
