namespace AlvorPay.Modules.Payments.Infrastructure.Endpoints.Portal;

public sealed record MethodVolume(string Method, MoneyResponse Collected, long Succeeded);
