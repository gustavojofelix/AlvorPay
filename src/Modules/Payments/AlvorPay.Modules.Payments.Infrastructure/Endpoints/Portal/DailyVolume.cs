namespace AlvorPay.Modules.Payments.Infrastructure.Endpoints.Portal;

public sealed record DailyVolume(DateOnly Day, MoneyResponse Collected, long Succeeded);
