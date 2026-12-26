namespace AlvorPay.Modules.Identity.Infrastructure.Endpoints.SignIn;

/// <param name="Key">For typing into the app.</param>
/// <param name="Uri">For a QR code. Create the picture in the browser, never with an online service.</param>
public sealed record AuthenticatorKeyResponse(string Key, string Uri);
