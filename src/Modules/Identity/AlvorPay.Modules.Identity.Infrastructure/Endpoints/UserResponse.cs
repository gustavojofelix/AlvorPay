using AlvorPay.Modules.Identity.Domain;

namespace AlvorPay.Modules.Identity.Infrastructure.Endpoints;

public sealed record UserResponse(Guid Id, string Name, string Email, bool IsEmailVerified)
{
    internal static UserResponse From(User user) =>
        new(user.Id, user.Name, user.Email, user.EmailConfirmedAt is not null);
}
