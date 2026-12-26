using AlvorPay.BuildingBlocks.Domain.Results;
using AlvorPay.Modules.Audit.Contracts;
using AlvorPay.Modules.Identity.Application;
using AlvorPay.Modules.Identity.Application.Access;
using AlvorPay.Modules.Identity.Domain;
using AlvorPay.Modules.Merchants.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace AlvorPay.Admin;

/// <summary>Creates the first people. After that, they invite others through the API.</summary>
internal static class IdentityCommands
{
    public const string Usage =
        """
          invite-staff <email> <role> <name>            ADMINISTRATOR, OPERATIONS, FINANCE or SUPPORT
          invite-member <merchant ID> <email> <role> <name>
                                                        OWNER, ADMINISTRATOR, DEVELOPER, FINANCE or VIEWER
          seed-demo <email>                             Sandbox only: a merchant, an application and an API key,
                                                        and an invitation as its owner and as Alvor staff

        """;

    /// <returns>Null when the arguments are not an identity command.</returns>
    public static async Task<Result<string>?> RunAsync(
        IReadOnlyList<string> args,
        IServiceProvider services,
        Actor actor,
        CancellationToken cancellationToken)
    {
        InvitationHandler handler = services.GetRequiredService<InvitationHandler>();
        switch (args)
        {
            case ["invite-staff", var email, var role, var name]:
                return TryParse(role, out StaffRole staffRole)
                    ? AdminCommands.Text(
                        await handler.InviteStaffAsync(name, email, staffRole, actor, cancellationToken))
                    : UnknownRole(role);
            case ["invite-member", var id, var email, var role, var name] when Guid.TryParse(id, out Guid merchantId):
                if (!TryParse(role, out MerchantRole merchantRole))
                {
                    return UnknownRole(role);
                }

                return await services.GetRequiredService<MerchantsDbContext>().Merchants
                    .AnyAsync(merchant => merchant.Id == merchantId, cancellationToken)
                        ? AdminCommands.Text(await handler.InviteMemberAsync(
                            merchantId, name, email, merchantRole, inviterRole: null, actor, cancellationToken))
                        : Result.Failure<string>(new Error(
                            "MERCHANT_NOT_FOUND", "The merchant does not exist.", ErrorType.NotFound));
            default:
                return null;
        }
    }

    private static bool TryParse<TRole>(string text, out TRole role)
        where TRole : struct, Enum =>
        Enum.TryParse(text, ignoreCase: true, out role) && Enum.IsDefined(role) && !char.IsAsciiDigit(text[0]);

    private static Result<string> UnknownRole(string role) =>
        Result.Failure<string>(IdentityErrors.Invalid($"There is no role '{role}'."));
}
