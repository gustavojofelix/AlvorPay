using AlvorPay.BuildingBlocks.Infrastructure.Http;
using AlvorPay.Modules.Payments.Domain;
using FastEndpoints;

namespace AlvorPay.Modules.Payments.Infrastructure.Endpoints;

public sealed class CreatePaymentValidator : Validator<CreatePaymentRequest>
{
    public CreatePaymentValidator()
    {
        Include(new OrderValidator());
        RuleFor(request => request.Method).MustBe<CreatePaymentRequest, PaymentMethod>();
        RuleFor(request => request.CustomerPhoneNumber).MustBePhoneNumber();
    }
}
