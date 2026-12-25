namespace AlvorPay.Modules.Payments.Application.Creation;

/// <param name="IsReplay">True when an earlier request with the same key created the payment.</param>
public sealed record CreatedPayment(PaymentView Payment, bool IsReplay);
