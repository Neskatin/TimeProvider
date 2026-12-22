namespace SecureHive.TimeProvider.Abstractions;

public static class DateTimeOffsetExtensions
{
    /// <summary>
    /// Converts the specified <see cref="DateTimeOffset"/> to a <see cref="DateOnly"/> instance,
    /// capturing only the date portion of the <see cref="DateTimeOffset"/>.
    /// </summary>
    /// <param name="dateTimeOffset">The <see cref="DateTimeOffset"/> to be converted.</param>
    /// <returns>A <see cref="DateOnly"/> instance representing the date portion of the input <see cref="DateTimeOffset"/>.</returns>
    public static DateOnly ToDateOnly(this DateTimeOffset dateTimeOffset) => DateOnly.FromDateTime(dateTimeOffset.DateTime);

    /// <summary>
    /// Converts the specified <see cref="DateTimeOffset"/> to a <see cref="TimeOnly"/> instance,
    /// capturing only the time portion of the <see cref="DateTimeOffset"/>.
    /// </summary>
    /// <param name="dateTimeOffset">The <see cref="DateTimeOffset"/> to be converted.</param>
    /// <returns>A <see cref="TimeOnly"/> instance representing the time portion of the input <see cref="DateTimeOffset"/>.</returns>
    public static TimeOnly ToTimeOnly(this DateTimeOffset dateTimeOffset) => TimeOnly.FromDateTime(dateTimeOffset.DateTime);

    /// <summary>
    /// Converts the specified <see cref="DateTimeOffset"/> to the project's time zone,
    /// utilizing the offset defined in the project's configuration.
    /// </summary>
    /// <param name="dateTimeOffset">The <see cref="DateTimeOffset"/> to be converted.</param>
    /// <returns>A <see cref="DateTimeOffset"/> instance adjusted to the project's time zone offset.</returns>
    public static DateTimeOffset ToProjectTimeZone(this DateTimeOffset dateTimeOffset) =>
        TimeZoneInfo.ConvertTime(dateTimeOffset, ProjectTimeZone.TimeZoneInfo);

    /// <summary>
    /// Converts the specified <see cref="DateTimeOffset"/> to a <see cref="DateOnly"/> instance,
    /// adjusted to the project's time zone defined in the configuration.
    /// </summary>
    /// <param name="dateTimeOffset">The <see cref="DateTimeOffset"/> to be converted.</param>
    /// <returns>A <see cref="DateOnly"/> instance representing the date portion of the input <see cref="DateTimeOffset"/>,
    /// adjusted to the project's time zone.</returns>
    public static DateOnly ToProjectDate(this DateTimeOffset dateTimeOffset) => dateTimeOffset.ToProjectTimeZone().ToDateOnly();

    /// <summary>
    /// Converts the specified <see cref="DateTimeOffset"/> to a <see cref="TimeOnly"/> instance,
    /// adjusted to the project's time zone, capturing only the time portion of the adjusted <see cref="DateTimeOffset"/>.
    /// </summary>
    /// <param name="dateTimeOffset">The <see cref="DateTimeOffset"/> to be converted.</param>
    /// <returns>A <see cref="TimeOnly"/> instance representing the time portion of the input <see cref="DateTimeOffset"/>,
    /// adjusted to the project's time zone.</returns>
    public static TimeOnly ToProjectTime(this DateTimeOffset dateTimeOffset) => dateTimeOffset.ToProjectTimeZone().ToTimeOnly();

    /// <summary>
    /// Returns the next working day, skipping weekends and optional holidays.
    /// </summary>
    /// <param name="date">The starting Date to find the next working day from.</param>
    /// <param name="holidays">Optional set of holiday dates to skip. If null, only weekends are considered non-working days.</param>
    /// <returns>A DateTime representing the next working day after the given date, excluding weekends and specified holidays.</returns>
    public static DateTimeOffset NextWorkingDay(this DateTimeOffset date, HashSet<DateTimeOffset>? holidays = null)
    {
        date = date.AddDays(1);

        while (date.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday || (holidays is not null && date.IsHoliday(holidays)))
            date = date.AddDays(1);

        return date;
    }

    /// <summary>
    /// Determines whether the specified date falls on a weekend (Saturday or Sunday).
    /// </summary>
    /// <param name="date">The date to check.</param>
    /// <returns>True if the date is a weekend day; otherwise, false.</returns>
    public static bool IsWeekend(this DateTimeOffset date) => date.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday;

    /// <summary>
    /// Determines whether the specified date falls on a weekday (Monday through Friday).
    /// </summary>
    /// <param name="date">The date to check.</param>
    /// <returns>True if the date is a weekday; otherwise, false.</returns>
    public static bool IsWeekday(this DateTimeOffset date) => !date.IsWeekend();

    /// <summary>
    /// Determines whether the specified date is a holiday.
    /// </summary>
    /// <remarks>Only the calendar date is compared, each value in its own offset; the time of day is ignored.</remarks>
    /// <param name="date">The date to check.</param>
    /// <param name="holidays">Optional set of holiday dates to skip. If null, it returns false.</param>
    /// <returns>True if the date is a holiday; otherwise, false.</returns>
    public static bool IsHoliday(this DateTimeOffset date, HashSet<DateTimeOffset>? holidays = null) =>
        holidays?.Any(holiday => holiday.Date == date.Date) ?? false;

    /// <summary>
    /// Determines whether the specified date is a working day (not a weekend or holiday).
    /// </summary>
    /// <param name="date">The date to check.</param>
    /// <param name="holidays">Optional set of holiday dates to skip. If null, only weekends are considered non-working days.</param>
    /// <returns>True if the date is a working day; otherwise, false.</returns>
    public static bool IsWorkingDay(this DateTimeOffset date, HashSet<DateTimeOffset>? holidays = null) =>
        !date.IsWeekend() && !date.IsHoliday(holidays);

    /// <summary>
    /// Adds the specified number of working days to the date.
    /// </summary>
    /// <param name="date">The starting date.</param>
    /// <param name="days">The number of working days to add.</param>
    /// <param name="holidays">Optional set of holiday dates to skip. If null, only weekends are considered non-working days.</param>
    /// <returns>A new date that adds the specified number of working days to the original date.</returns>
    public static DateTimeOffset AddWorkingDays(this DateTimeOffset date, int days, HashSet<DateTimeOffset>? holidays = null)
    {
        while (days > 0)
        {
            date = date.AddDays(1);
            if (date.IsWorkingDay(holidays))
                days--;
        }

        return date;
    }

    /// <summary>
    /// Removes the specified number of working days from the date.
    /// </summary>
    /// <param name="date">The starting date.</param>
    /// <param name="days">The number of working days to remove.</param>
    /// <param name="holidays">Optional set of holiday dates to skip. If null, only weekends are considered non-working days.</param>
    /// <returns>A new date that removes the specified number of working days from the original date.</returns>
    public static DateTimeOffset RemoveWorkingDays(this DateTimeOffset date, int days, HashSet<DateTimeOffset>? holidays = null)
    {
        while (days > 0)
        {
            date = date.AddDays(-1);
            if (date.IsWorkingDay(holidays))
                days--;
        }

        return date;
    }
}
