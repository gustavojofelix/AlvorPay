namespace AlvorPay.IntegrationTests.Identity;

/// <summary>Keeps cookies and copies the forgery token into a header, as a browser with Angular does.</summary>
public sealed class BrowserHandler : DelegatingHandler
{
    public Dictionary<string, string> Cookies { get; } = [];

    /// <summary>The last <c>Set-Cookie</c> headers, for checking their attributes.</summary>
    public IReadOnlyList<string> LastSetCookies { get; private set; } = [];

    public bool SendsForgeryToken { get; set; } = true;

    protected override async Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        if (Cookies.Count > 0)
        {
            request.Headers.Add("Cookie", string.Join("; ", Cookies.Select(cookie => $"{cookie.Key}={cookie.Value}")));
        }

        if (SendsForgeryToken && Cookies.TryGetValue("XSRF-TOKEN", out string? token))
        {
            request.Headers.Add("X-XSRF-TOKEN", token);
        }

        HttpResponseMessage response = await base.SendAsync(request, cancellationToken);
        if (response.Headers.TryGetValues("Set-Cookie", out IEnumerable<string>? values))
        {
            LastSetCookies = [.. values];
            foreach (string cookie in LastSetCookies)
            {
                string[] pair = cookie.Split(';')[0].Split('=', 2);
                if (pair[1].Length == 0)
                {
                    Cookies.Remove(pair[0]);
                }
                else
                {
                    Cookies[pair[0]] = pair[1];
                }
            }
        }

        return response;
    }
}
