using System.Diagnostics.Contracts;

namespace Soenneker.Extensions.DateTime.Quarter;

/// <summary>
/// Provides extension methods for <see cref="System.DateTime"/> to handle quarter calculations.
/// </summary>
public static class DateTimeQuarterExtension
{
    /// <summary>
    /// Adjusts the specified <paramref name="dateTime"/> to the start of its quarter.
    /// </summary>
    /// <param name="dateTime">The date and time to adjust.</param>
    /// <returns>A <see cref="System.DateTime"/> representing the first moment of the quarter.</returns>
    [Pure]
    public static System.DateTime ToStartOfQuarter(this System.DateTime dateTime)
    {
        (int year, int month, _) = dateTime;
        return new System.DateTime(year, (month - 1) / 3 * 3 + 1, 1, 0, 0, 0, dateTime.Kind);
    }

    /// <summary>
    /// Returns midnight on the first day of the calendar quarter following the one containing the value.
    /// </summary>
    /// <param name="dateTime">The date and time to adjust.</param>
    /// <returns>The start of the next quarter.</returns>
    [Pure]
    public static System.DateTime ToStartOfNextQuarter(this System.DateTime dateTime)
    {
        return ShiftQuarterStart(dateTime, 1);
    }

    /// <summary>
    /// Returns midnight on the first day of the calendar quarter preceding the one containing the value.
    /// </summary>
    /// <param name="dateTime">The date and time to adjust.</param>
    /// <returns>The start of the previous quarter.</returns>
    [Pure]
    public static System.DateTime ToStartOfPreviousQuarter(this System.DateTime dateTime)
    {
        return ShiftQuarterStart(dateTime, -1);
    }

    /// <summary>
    /// Adjusts the specified <paramref name="dateTime"/> to the end of its quarter.
    /// </summary>
    /// <param name="dateTime">The date and time to adjust.</param>
    /// <returns>A <see cref="System.DateTime"/> representing the last moment of the quarter.</returns>
    [Pure]
    public static System.DateTime ToEndOfQuarter(this System.DateTime dateTime)
    {
        return ShiftQuarterStart(dateTime, 1).AddTicks(-1);
    }

    /// <summary>
    /// Returns the final tick of the calendar quarter following the one containing the value.
    /// </summary>
    /// <param name="dateTime">The date and time to adjust.</param>
    /// <returns>The end of the next quarter.</returns>
    [Pure]
    public static System.DateTime ToEndOfNextQuarter(this System.DateTime dateTime)
    {
        // The following month may lie beyond DateTime.MaxValue.
        // The last representable period can end without a representable following midnight.
        if (dateTime.Year != 9999)
            return ShiftQuarterStart(dateTime, 2).AddTicks(-1);

        System.DateTime lastMonth = dateTime.ToStartOfNextQuarter().AddMonths(2);
        int days = System.DateTime.DaysInMonth(lastMonth.Year, lastMonth.Month);
        return lastMonth.AddTicks(days * System.TimeSpan.TicksPerDay - 1);
    }

    /// <summary>
    /// Returns the final tick of the calendar quarter preceding the one containing the value.
    /// </summary>
    /// <param name="dateTime">The date and time to adjust.</param>
    /// <returns>The end of the previous quarter.</returns>
    [Pure]
    public static System.DateTime ToEndOfPreviousQuarter(this System.DateTime dateTime)
    {
        return dateTime.ToStartOfQuarter().AddTicks(-1);
    }

    /// <summary>
    /// Returns the start of the current local quarter as a UTC value.
    /// </summary>
    /// <param name="utcNow">The UTC date and time to convert and adjust.</param>
    /// <param name="tzInfo">The time zone to convert to.</param>
    /// <returns>The first valid instant of the current local quarter, expressed in UTC.</returns>
    [Pure]
    public static System.DateTime ToStartOfTzQuarter(this System.DateTime utcNow, System.TimeZoneInfo tzInfo)
    {
        return GetStartOfTzQuarter(utcNow, tzInfo, 0);
    }

    /// <summary>
    /// Returns the start of the next local quarter as a UTC value.
    /// </summary>
    /// <param name="utcNow">The UTC date and time to convert and adjust.</param>
    /// <param name="tzInfo">The time zone to convert to.</param>
    /// <returns>The first valid instant of the next local quarter, expressed in UTC.</returns>
    [Pure]
    public static System.DateTime ToStartOfNextTzQuarter(this System.DateTime utcNow, System.TimeZoneInfo tzInfo)
    {
        return GetStartOfTzQuarter(utcNow, tzInfo, 1);
    }

    /// <summary>
    /// Adjusts the specified UTC <paramref name="utcNow"/>, converted to the time zone specified by <paramref name="tzInfo"/>, to the start of the previous quarter in that time zone.
    /// </summary>
    /// <param name="utcNow">The UTC date and time to convert and adjust.</param>
    /// <param name="tzInfo">The time zone to convert to.</param>
    /// <returns>A <see cref="System.DateTime"/> representing the first moment of the previous quarter in UTC, adjusted for the specified time zone.</returns>
    [Pure]
    public static System.DateTime ToStartOfPreviousTzQuarter(this System.DateTime utcNow, System.TimeZoneInfo tzInfo)
    {
        return GetStartOfTzQuarter(utcNow, tzInfo, -1);
    }

    /// <summary>
    /// Converts the specified UTC <paramref name="utcNow"/> to the time zone specified by <paramref name="tzInfo"/>, and adjusts it to the end of its quarter in that time zone.
    /// </summary>
    /// <param name="utcNow">The UTC date and time to convert and adjust.</param>
    /// <param name="tzInfo">The time zone to convert to.</param>
    /// <returns>A <see cref="System.DateTime"/> representing the last moment of the quarter in UTC, adjusted for the specified time zone.</returns>
    [Pure]
    public static System.DateTime ToEndOfTzQuarter(this System.DateTime utcNow, System.TimeZoneInfo tzInfo)
    {
        return GetStartOfTzQuarter(utcNow, tzInfo, 1).AddTicks(-1);
    }

    /// <summary>
    /// Adjusts the specified UTC <paramref name="utcNow"/>, converted to the time zone specified by <paramref name="tzInfo"/>, to the end of the next quarter in that time zone.
    /// </summary>
    /// <param name="utcNow">The UTC date and time to convert and adjust.</param>
    /// <param name="tzInfo">The time zone to convert to.</param>
    /// <returns>A <see cref="System.DateTime"/> representing the last moment of the next quarter in UTC, adjusted for the specified time zone.</returns>
    [Pure]
    public static System.DateTime ToEndOfNextTzQuarter(this System.DateTime utcNow, System.TimeZoneInfo tzInfo)
    {
        return GetStartOfTzQuarter(utcNow, tzInfo, 2).AddTicks(-1);
    }

    /// <summary>
    /// Adjusts the specified UTC <paramref name="utcNow"/>, converted to the time zone specified by <paramref name="tzInfo"/>, to the end of the previous quarter in that time zone.
    /// </summary>
    /// <param name="utcNow">The UTC date and time to convert and adjust.</param>
    /// <param name="tzInfo">The time zone to convert to.</param>
    /// <returns>A <see cref="System.DateTime"/> representing the last moment of the previous quarter in UTC, adjusted for the specified time zone.</returns>
    [Pure]
    public static System.DateTime ToEndOfPreviousTzQuarter(this System.DateTime utcNow, System.TimeZoneInfo tzInfo)
    {
        return GetStartOfTzQuarter(utcNow, tzInfo, 0).AddTicks(-1);
    }

    private static System.DateTime GetStartOfTzQuarter(System.DateTime utc, System.TimeZoneInfo timeZoneInfo, int quarterOffset)
    {
        System.DateTime utcInstant = utc.Kind == System.DateTimeKind.Utc
            ? utc
            : System.DateTime.SpecifyKind(utc, System.DateTimeKind.Utc);
        if (ReferenceEquals(timeZoneInfo, System.TimeZoneInfo.Utc))
        {
            return quarterOffset == 0 ? utcInstant.ToStartOfQuarter() : ShiftQuarterStart(utcInstant, quarterOffset);
        }

        System.DateTime local = System.TimeZoneInfo.ConvertTimeFromUtc(utcInstant, timeZoneInfo);
        System.DateTime start = quarterOffset == 0 ? local.ToStartOfQuarter() : ShiftQuarterStart(local, quarterOffset);
        System.DateTime boundary = System.DateTime.SpecifyKind(start, System.DateTimeKind.Unspecified);

        ref var cache = ref _lastBoundary;
        bool sameZone = ReferenceEquals(cache.Zone, timeZoneInfo);
        if (sameZone)
        {
            if (cache.Local == boundary)
                return cache.Utc;
            if (cache.PreviousLocal == boundary)
                return cache.PreviousUtc;
        }

        System.DateTime resolved = ResolveUncached(boundary, timeZoneInfo);
        cache = sameZone
            ? (timeZoneInfo, boundary, resolved, cache.Local, cache.Utc)
            : (timeZoneInfo, boundary, resolved, boundary, resolved);
        return resolved;
    }

    // Keep both ends of a range on this thread. Changing zones replaces both entries.
    [System.ThreadStatic]
    private static (System.TimeZoneInfo? Zone, System.DateTime Local, System.DateTime Utc, System.DateTime PreviousLocal, System.DateTime PreviousUtc) _lastBoundary;

    private static System.DateTime ResolveUncached(System.DateTime boundary, System.TimeZoneInfo timeZoneInfo)
    {
        while (timeZoneInfo.IsInvalidTime(boundary))
            boundary = boundary.AddMinutes(1);

        if (timeZoneInfo.IsAmbiguousTime(boundary))
        {
            System.TimeSpan[] offsets = timeZoneInfo.GetAmbiguousTimeOffsets(boundary);
            System.TimeSpan chosenOffset = offsets[0] >= offsets[1] ? offsets[0] : offsets[1];
            return System.DateTime.SpecifyKind(boundary - chosenOffset, System.DateTimeKind.Utc);
        }

        return System.TimeZoneInfo.ConvertTimeToUtc(boundary, timeZoneInfo);
    }

    private static System.DateTime ShiftQuarterStart(System.DateTime dateTime, int quarterOffset)
    {
        (int year, int month, _) = dateTime;

        // Preserve the original validation order near the representable limits.
        if (year is 1 or 9999)
            return dateTime.ToStartOfQuarter().AddMonths(quarterOffset * 3);

        int target = ((month - 1) / 3 + quarterOffset) * 3 + 1;
        if (target > 12)
        {
            target -= 12;
            year++;
        }
        else if (target < 1)
        {
            target += 12;
            year--;
        }

        return new System.DateTime(year, target, 1, 0, 0, 0, dateTime.Kind);
    }
}
