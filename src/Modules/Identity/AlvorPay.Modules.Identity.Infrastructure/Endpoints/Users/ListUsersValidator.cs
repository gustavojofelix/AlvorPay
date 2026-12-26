using AlvorPay.BuildingBlocks.Infrastructure.Http;
using FastEndpoints;

namespace AlvorPay.Modules.Identity.Infrastructure.Endpoints.Users;

public sealed class ListUsersValidator : Validator<ListUsersRequest>
{
    public ListUsersValidator() => this.ValidatePage();
}
