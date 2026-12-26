namespace AlvorPay.Modules.Payments.Domain;

/// <summary>Something about a refund that a person must look at. The payment keeps the review.</summary>
public sealed record RefundConcern(ReviewReason Reason, string Details);
