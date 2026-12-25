using AlvorPay.Modules.Payments.Application;

namespace AlvorPay.Modules.Payments.Infrastructure.Endpoints;

/// <param name="NextCursor">Send it as <c>cursor</c> to get the next page. Null on the last page.</param>
public sealed record PaymentPage(IReadOnlyList<PaymentView> Items, Guid? NextCursor);
