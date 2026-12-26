using AlvorPay.Modules.Identity.Domain;

namespace AlvorPay.Modules.Identity.Infrastructure.Endpoints;

internal static class UserStatus
{
    public static string Describe(User user) => user switch
    {
        { IsActive: false } => "DISABLED",
        { PasswordHash: null } => "INVITED",
        _ => "ACTIVE",
    };
}
