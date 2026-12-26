using FastEndpoints;

namespace AlvorPay.Modules.Payments.Infrastructure.Endpoints;

public sealed class ListPaymentsValidator : Validator<ListPaymentsRequest>
{
    public ListPaymentsValidator() => Include(new PaymentFilterValidator());
}
