namespace AlvorPay.Modules.Payments.Infrastructure.Endpoints.Portal;

/// <param name="MerchantId">The merchant.</param>
/// <param name="Range">The days it covers.</param>
/// <param name="Collected">The payments that succeeded.</param>
/// <param name="PreviouslyCollected">The same for as many days just before.</param>
/// <param name="Refunded">The refunds that were requested in these days and succeeded.</param>
/// <param name="Counts">Payments by status, including zeros.</param>
/// <param name="Daily">Every day, including those without payments.</param>
/// <param name="Methods">Only methods with payments that succeeded.</param>
public sealed record PaymentReportResponse(
    Guid MerchantId,
    DayRange Range,
    MoneyResponse Collected,
    MoneyResponse PreviouslyCollected,
    MoneyResponse Refunded,
    IReadOnlyDictionary<string, long> Counts,
    IReadOnlyList<DailyVolume> Daily,
    IReadOnlyList<MethodVolume> Methods);
