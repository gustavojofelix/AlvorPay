namespace AlvorPay.Modules.Reconciliation.Application;

/// <summary>A batch that a worker has reserved.</summary>
public sealed record BatchWork(Guid BatchId, string ProviderCode, DateTimeOffset From, DateTimeOffset To);
