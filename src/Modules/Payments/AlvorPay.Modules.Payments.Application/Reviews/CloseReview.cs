using AlvorPay.Modules.Audit.Contracts;

namespace AlvorPay.Modules.Payments.Application.Reviews;

/// <param name="ReviewId">The review to close.</param>
/// <param name="Resolution">What was found and done. Never include personal data.</param>
/// <param name="Actor">Who closes it.</param>
public sealed record CloseReview(Guid ReviewId, string Resolution, Actor Actor);
