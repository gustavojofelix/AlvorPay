namespace AlvorPay.Modules.Payments.Infrastructure.Endpoints.Admin;

public sealed class CloseReviewRequest
{
    public Guid Id { get; set; }

    /// <summary>What was found and done. Never include personal data.</summary>
    public string? Resolution { get; set; }
}
