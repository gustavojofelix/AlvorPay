using AlvorPay.BuildingBlocks.Infrastructure.Http;
using AlvorPay.Modules.Payments.Domain;
using FastEndpoints;
using FluentValidation;

namespace AlvorPay.Modules.Payments.Infrastructure.Endpoints.Checkout;

public sealed class CreateCheckoutSessionValidator : Validator<CreateCheckoutSessionRequest>
{
    private const int MaxMethods = 10;

    public CreateCheckoutSessionValidator()
    {
        Include(new OrderValidator());
        RuleFor(request => request.Methods).Must(methods => methods is null || methods.Count <= MaxMethods)
            .WithMessage($"Can have up to {MaxMethods} values.");
        RuleForEach(request => request.Methods).MustBe<CreateCheckoutSessionRequest, PaymentMethod>();
    }
}
