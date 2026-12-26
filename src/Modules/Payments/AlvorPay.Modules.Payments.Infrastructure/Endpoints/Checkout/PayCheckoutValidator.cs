using AlvorPay.BuildingBlocks.Infrastructure.Http;
using AlvorPay.Modules.Payments.Domain;
using FastEndpoints;

namespace AlvorPay.Modules.Payments.Infrastructure.Endpoints.Checkout;

public sealed class PayCheckoutValidator : Validator<PayCheckoutRequest>
{
    public PayCheckoutValidator()
    {
        RuleFor(request => request.IdempotencyKey).MustBeIdempotencyKey();
        RuleFor(request => request.Method).MustBe<PayCheckoutRequest, PaymentMethod>();
        RuleFor(request => request.CustomerPhoneNumber).MustBePhoneNumber();
    }
}
