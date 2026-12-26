using FastEndpoints;

namespace AlvorPay.Modules.Payments.Infrastructure.Endpoints.Admin;

public sealed class ListAllPaymentsValidator : Validator<ListAllPaymentsRequest>
{
    public ListAllPaymentsValidator() => Include(new PaymentFilterValidator());
}
