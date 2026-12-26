namespace AlvorPay.BuildingBlocks.Infrastructure.Http;

/// <summary>One page of a list. Send the cursor with the next request; null means the last page.</summary>
public sealed record CursorPage<T>(IReadOnlyList<T> Items, Guid? NextCursor);
