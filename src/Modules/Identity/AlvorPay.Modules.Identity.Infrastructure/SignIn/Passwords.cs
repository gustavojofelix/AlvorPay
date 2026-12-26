using AlvorPay.BuildingBlocks.Domain.Results;
using AlvorPay.Modules.Identity.Application;
using AlvorPay.Modules.Identity.Domain;
using Microsoft.AspNetCore.Identity;

namespace AlvorPay.Modules.Identity.Infrastructure.SignIn;

internal sealed class Passwords(UserManager<User> manager) : IPasswords
{
    private static readonly User Nobody = User.Invite("Nobody", "nobody@example.invalid", null, DateTimeOffset.UnixEpoch);

    // Hashing an unknown user's password against this takes as long as checking a real one.
    private static readonly Lazy<string> NobodysHash =
        new(() => new PasswordHasher<User>().HashPassword(Nobody, Guid.NewGuid().ToString()));

    public async Task<bool> CheckAsync(User? user, string password)
    {
        if (user?.PasswordHash is null)
        {
            manager.PasswordHasher.VerifyHashedPassword(Nobody, NobodysHash.Value, password);
            return false;
        }

        return await manager.CheckPasswordAsync(user, password);
    }

    public async Task<Result> SetAsync(User user, string password)
    {
        // Checked before the old password is removed, so that a refusal changes nothing.
        foreach (IPasswordValidator<User> validator in manager.PasswordValidators)
        {
            IdentityResult valid = await validator.ValidateAsync(manager, user, password);
            if (!valid.Succeeded)
            {
                return Result.Failure(IdentityErrors.WeakPassword(
                    string.Join(' ', valid.Errors.Select(error => error.Description))));
            }
        }

        await manager.RemovePasswordAsync(user);
        IdentityResult added = await manager.AddPasswordAsync(user, password);
        return added.Succeeded
            ? Result.Success()
            : throw new InvalidOperationException("ASP.NET Core Identity refused a valid password.");
    }
}
