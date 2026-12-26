namespace AlvorPay.BuildingBlocks.Infrastructure.Http;

/// <summary>The part of a list request that chooses the page.</summary>
public abstract class PageRequest
{
    public Guid? Cursor { get; set; }

    public int? Limit { get; set; }

    // A method, so that it does not appear as a query parameter.
    public int GetPageSize() => Limit ?? Paging.DefaultLimit;
}
