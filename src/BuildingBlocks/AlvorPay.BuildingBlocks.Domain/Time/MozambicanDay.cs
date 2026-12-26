namespace AlvorPay.BuildingBlocks.Domain.Time;

/// <summary>Days as merchants see them. Mozambique is two hours ahead of UTC all year.</summary>
public static class MozambicanDay
{
    public static readonly TimeSpan Offset = TimeSpan.FromHours(2);

    public static DateOnly Of(DateTimeOffset time) => DateOnly.FromDateTime(time.ToOffset(Offset).DateTime);

    /// <summary>The first moment of a day, in UTC as PostgreSQL needs it.</summary>
    public static DateTimeOffset StartOf(DateOnly day) =>
        new DateTimeOffset(day.ToDateTime(TimeOnly.MinValue), Offset).ToUniversalTime();
}
