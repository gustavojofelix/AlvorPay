using AlvorPay.Modules.Identity.Domain;

namespace AlvorPay.Modules.Identity.Infrastructure.Email;

/// <summary>The text of each email, in Portuguese and then in English.</summary>
internal static class EmailTexts
{
    public static (string Subject, string Body) For(LinkPurpose purpose, string portalUrl, string token)
    {
        string page = purpose switch
        {
            LinkPurpose.Invitation => "accept-invitation",
            LinkPurpose.PasswordReset => "reset-password",
            LinkPurpose.EmailVerification => "verify-email",
            _ => throw new ArgumentOutOfRangeException(nameof(purpose)),
        };
        string link = $"{portalUrl.TrimEnd('/')}/{page}?token={token}";
        (string subject, string portuguese, string english) = purpose switch
        {
            LinkPurpose.Invitation => (
                "Convite para o AlvorPay / Invitation to AlvorPay",
                "Recebeu um convite para usar o AlvorPay. Escolha a sua palavra-passe aqui:",
                "You have been invited to AlvorPay. Choose your password here:"),
            LinkPurpose.PasswordReset => (
                "Nova palavra-passe do AlvorPay / New AlvorPay password",
                "Alguém pediu uma nova palavra-passe para a sua conta. Se foi você, escolha-a aqui:",
                "Someone asked for a new password for your account. If it was you, choose it here:"),
            _ => (
                "Confirme o seu email / Confirm your email address",
                "Confirme que este endereço é seu:",
                "Confirm that this address is yours:"),
        };
        return (
            subject,
            $"""
            {portuguese}
            {link}
            Se não esperava esta mensagem, ignore-a.

            {english}
            {link}
            If you did not expect this message, ignore it.
            """);
    }
}
