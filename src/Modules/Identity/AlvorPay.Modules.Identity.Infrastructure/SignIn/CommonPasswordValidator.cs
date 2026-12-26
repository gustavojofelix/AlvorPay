using AlvorPay.Modules.Identity.Domain;
using Microsoft.AspNetCore.Identity;

namespace AlvorPay.Modules.Identity.Infrastructure.SignIn;

/// <summary>Refuses passwords that attackers try first, and ones built from the person's own details.</summary>
internal sealed class CommonPasswordValidator : IPasswordValidator<User>
{
    private const int MinDistinctCharacters = 5;
    private const int MinPartLength = 4;

    // Compared without digits and symbols at the end, so "Password123!" counts as "password".
    private static readonly HashSet<string> CommonWords = new(StringComparer.OrdinalIgnoreCase)
    {
        "password", "passwordpassword", "senha", "senhasenha", "qwerty", "qwertyuiop", "qwertyuiopasdf",
        "letmein", "welcome", "bemvindo", "administrator", "administrador", "admin", "iloveyou", "changeme",
        "alvorpay", "alvor", "mozambique", "mocambique", "moçambique", "maputo", "abcdefghijkl", "football",
        "futebol", "benfica", "sporting", "portugal", "superman", "princess", "sunshine", "trustno",
        "passw0rd", "p@ssword", "p@ssw0rd", "minhasenha", "mysecretpassword", "correcthorsebatterystaple",
    };

    public Task<IdentityResult> ValidateAsync(UserManager<User> manager, User user, string? password)
    {
        ArgumentNullException.ThrowIfNull(user);
        string text = password ?? string.Empty;
        string word = text.TrimEnd([.. text.Where(letter => !char.IsLetter(letter)).Distinct()]);
        bool isWeak = text.Distinct().Count() < MinDistinctCharacters
            || word.Length == 0
            || CommonWords.Contains(word)
            || ContainsPartOf(text, user.Email.Split('@')[0])
            || user.Name.Split(' ').Any(part => ContainsPartOf(text, part));
        return Task.FromResult(isWeak
            ? IdentityResult.Failed(new IdentityError
            {
                Code = "PasswordTooCommon",
                Description = "Choose a password that is harder to guess, without your name or address.",
            })
            : IdentityResult.Success);
    }

    private static bool ContainsPartOf(string password, string part) =>
        part.Length >= MinPartLength && password.Contains(part, StringComparison.OrdinalIgnoreCase);
}
