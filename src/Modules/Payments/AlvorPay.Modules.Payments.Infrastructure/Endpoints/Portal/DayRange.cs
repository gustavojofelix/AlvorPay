namespace AlvorPay.Modules.Payments.Infrastructure.Endpoints.Portal;

/// <summary>Both days are included.</summary>
public sealed record DayRange(DateOnly From, DateOnly To);
