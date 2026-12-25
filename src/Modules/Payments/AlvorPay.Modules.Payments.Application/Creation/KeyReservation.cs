namespace AlvorPay.Modules.Payments.Application.Creation;

/// <param name="IsBusy">Another request with this key is still running.</param>
/// <param name="Existing">The earlier request with this key, if there was one.</param>
public sealed record KeyReservation(bool IsBusy, IdempotencyRecord? Existing);
