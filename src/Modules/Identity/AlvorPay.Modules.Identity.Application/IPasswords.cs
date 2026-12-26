using AlvorPay.BuildingBlocks.Domain.Results;
using AlvorPay.Modules.Identity.Domain;

namespace AlvorPay.Modules.Identity.Application;

/// <summary>Password rules, hashing and lockout, done by ASP.NET Core Identity.</summary>
public interface IPasswords
{
    /// <summary>
    /// Checks a password. Takes about as long without a user, so that the time does not reveal who has
    /// an account.
    /// </summary>
    Task<bool> CheckAsync(User? user, string password);

    /// <summary>Sets a password that meets the rules and changes the security stamp. Saves nothing.</summary>
    Task<Result> SetAsync(User user, string password);
}
