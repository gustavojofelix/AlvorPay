using AlvorPay.Modules.Payments.Domain;
using AlvorPay.Modules.Providers.Contracts;

namespace AlvorPay.Modules.Payments.Application.Refunds;

/// <summary>One saved instruction for a worker.</summary>
public sealed record RefundWork(
    PaymentWorkType Type,
    Guid RefundId,
    Guid PaymentId,
    Guid MerchantId,
    string ProviderCode,
    RefundSubmission Submission);
