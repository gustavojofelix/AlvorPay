using AlvorPay.Modules.Payments.Domain;
using AlvorPay.Modules.Providers.Contracts;

namespace AlvorPay.Modules.Payments.Application.Processing;

/// <summary>One saved instruction for a worker.</summary>
public sealed record PaymentWork(
    PaymentWorkType Type,
    Guid PaymentId,
    Guid MerchantId,
    string ProviderCode,
    PaymentSubmission Submission);
