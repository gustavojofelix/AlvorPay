using AlvorPay.Modules.Identity.Domain;
using Microsoft.AspNetCore.Identity;

namespace AlvorPay.Modules.Identity.Infrastructure.SignIn;

/// <summary>
/// Lets ASP.NET Core Identity read and change the password of a user that is already loaded. The use case
/// that loaded the user saves it, together with its audit record, so nothing is saved here.
/// </summary>
internal sealed class UserStore(TimeProvider timeProvider) : IUserPasswordStore<User>, IUserSecurityStampStore<User>
{
    public Task<string> GetUserIdAsync(User user, CancellationToken cancellationToken) =>
        Task.FromResult(user.Id.ToString());

    public Task<string?> GetUserNameAsync(User user, CancellationToken cancellationToken) =>
        Task.FromResult<string?>(user.Email);

    public Task<string?> GetNormalizedUserNameAsync(User user, CancellationToken cancellationToken) =>
        Task.FromResult<string?>(user.NormalizedEmail);

    public Task<string?> GetPasswordHashAsync(User user, CancellationToken cancellationToken) =>
        Task.FromResult(user.PasswordHash);

    public Task<bool> HasPasswordAsync(User user, CancellationToken cancellationToken) =>
        Task.FromResult(user.PasswordHash is not null);

    public Task SetPasswordHashAsync(User user, string? passwordHash, CancellationToken cancellationToken)
    {
        user.SetPasswordHash(passwordHash, timeProvider.GetUtcNow());
        return Task.CompletedTask;
    }

    public Task<string?> GetSecurityStampAsync(User user, CancellationToken cancellationToken) =>
        Task.FromResult<string?>(user.SecurityStamp);

    public Task SetSecurityStampAsync(User user, string stamp, CancellationToken cancellationToken)
    {
        user.SetSecurityStamp(stamp);
        return Task.CompletedTask;
    }

    public Task<IdentityResult> UpdateAsync(User user, CancellationToken cancellationToken) =>
        Task.FromResult(IdentityResult.Success);

    public Task SetNormalizedUserNameAsync(User user, string? normalizedName, CancellationToken cancellationToken) =>
        Task.CompletedTask;

    public Task SetUserNameAsync(User user, string? userName, CancellationToken cancellationToken) =>
        throw NotUsed();

    public Task<IdentityResult> CreateAsync(User user, CancellationToken cancellationToken) => throw NotUsed();

    public Task<IdentityResult> DeleteAsync(User user, CancellationToken cancellationToken) => throw NotUsed();

    public Task<User?> FindByIdAsync(string userId, CancellationToken cancellationToken) => throw NotUsed();

    public Task<User?> FindByNameAsync(string normalizedUserName, CancellationToken cancellationToken) =>
        throw NotUsed();

    public void Dispose()
    {
    }

    private static NotSupportedException NotUsed() =>
        new("Users are found, created and renamed through IIdentityStore.");
}
