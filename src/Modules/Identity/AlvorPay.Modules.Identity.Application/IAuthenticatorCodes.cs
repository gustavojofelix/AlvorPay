using AlvorPay.Modules.Identity.Domain;

namespace AlvorPay.Modules.Identity.Application;

/// <summary>Creates authenticator keys and checks their codes.</summary>
public interface IAuthenticatorCodes
{
    /// <summary>Gives the user a new key and returns it as text for the app.</summary>
    string Prepare(User user, DateTimeOffset now);

    /// <summary>Checks a six-digit code and marks it as used.</summary>
    bool Accept(User user, string code, DateTimeOffset now);
}
