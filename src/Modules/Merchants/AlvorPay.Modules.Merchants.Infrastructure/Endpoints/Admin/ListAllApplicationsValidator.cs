using AlvorPay.BuildingBlocks.Infrastructure.Http;
using FastEndpoints;

namespace AlvorPay.Modules.Merchants.Infrastructure.Endpoints.Admin;

public sealed class ListAllApplicationsValidator : Validator<ListAllApplicationsRequest>
{
    public ListAllApplicationsValidator() => this.ValidatePage();
}
