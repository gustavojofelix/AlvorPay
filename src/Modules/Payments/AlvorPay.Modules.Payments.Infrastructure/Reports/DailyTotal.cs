namespace AlvorPay.Modules.Payments.Infrastructure.Reports;

/// <summary>The payments of one day that share a method and a status. Amounts are in minor units.</summary>
internal sealed record DailyTotal(DateOnly Day, string Method, string Status, long Count, long Amount);
