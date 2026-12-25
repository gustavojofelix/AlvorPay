namespace AlvorPay.Modules.Payments.Infrastructure.Endpoints;

public sealed class ListPaymentsRequest
{
    /// <summary>Return only payments with this reference of yours.</summary>
    public string? MerchantReference { get; set; }

    /// <summary>The <c>nextCursor</c> of the previous page.</summary>
    public Guid? Cursor { get; set; }

    /// <summary>The page size, from 1 to 100. The default is 20.</summary>
    public int? Limit { get; set; }
}
