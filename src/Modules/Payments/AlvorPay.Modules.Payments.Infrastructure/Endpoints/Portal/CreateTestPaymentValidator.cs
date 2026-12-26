using FastEndpoints;

namespace AlvorPay.Modules.Payments.Infrastructure.Endpoints.Portal;

public sealed class CreateTestPaymentValidator : Validator<CreateTestPaymentRequest>
{
    public CreateTestPaymentValidator() => Include(new CreatePaymentValidator());
}
