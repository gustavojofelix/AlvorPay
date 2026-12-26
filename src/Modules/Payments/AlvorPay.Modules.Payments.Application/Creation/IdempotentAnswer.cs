namespace AlvorPay.Modules.Payments.Application.Creation;

/// <param name="Value">What was created.</param>
/// <param name="IsReplay">True when an earlier request with the same key created it.</param>
public sealed record IdempotentAnswer<T>(T Value, bool IsReplay);
