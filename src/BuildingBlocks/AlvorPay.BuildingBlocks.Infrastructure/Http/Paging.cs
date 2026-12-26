using FluentValidation;

namespace AlvorPay.BuildingBlocks.Infrastructure.Http;

/// <summary>Cursor pages over rows whose IDs begin with their creation time.</summary>
public static class Paging
{
    public const int DefaultLimit = 20;
    public const int MaxLimit = 100;

    /// <summary>Builds a page from one row more than the limit, which shows whether another page exists.</summary>
    public static CursorPage<T> ToPage<TRow, T>(
        this IReadOnlyList<TRow> rows,
        int limit,
        Func<TRow, T> convert,
        Func<TRow, Guid> getId)
    {
        ArgumentNullException.ThrowIfNull(rows);
        ArgumentNullException.ThrowIfNull(getId);
        return new CursorPage<T>(
            [.. rows.Take(limit).Select(convert)],
            rows.Count > limit ? getId(rows[limit - 1]) : null);
    }

    public static void ValidatePage<T>(this AbstractValidator<T> validator)
        where T : PageRequest
    {
        ArgumentNullException.ThrowIfNull(validator);
        validator.RuleFor(request => request.Limit).InclusiveBetween(1, MaxLimit)
            .WithMessage($"Must be from 1 to {MaxLimit}.");
    }
}
