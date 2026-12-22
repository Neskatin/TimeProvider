namespace SecureHive.TimeProvider.Abstractions;

public static class DateTimeExtensions
{
    /// <summary>
    /// Converts a given DateTime instance to a DateOnly instance, representing only the date portion of the DateTime.
    /// </summary>
    /// <param name="dateTime">The DateTime instance to be converted.</param>
    /// <returns>A DateOnly instance representing the date component of the given DateTime.</returns>
    public static DateOnly ToDateOnly(this DateTime dateTime) => DateOnly.FromDateTime(dateTime);

    /// <summary>
    /// Converts a given DateTime instance to a TimeOnly instance, representing only the time portion of the DateTime.
    /// </summary>
    /// <param name="dateTime">The DateTime instance to be converted.</param>
    /// <returns>A TimeOnly instance representing the time component of the given DateTime.</returns>
    public static TimeOnly ToTimeOnly(this DateTime dateTime) => TimeOnly.FromDateTime(dateTime);

    /// <summary>
    /// Returns the next working day, skipping weekends and optional holidays.
    /// </summary>
    /// <param name="date">The starting Date to find the next working day from.</param>
    /// <param name="holidays">Optional set of holiday dates to skip. If null, only weekends are considered non-working days.</param>
    /// <returns>A DateTime representing the next working day after the given date, excluding weekends and specified holidays.</returns>
    public static DateTime NextWorkingDay(this DateTime date, HashSet<DateTime>? holidays = null)
    {
        date = date.AddDays(1);

        while (date.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday || (holidays is not null && date.IsHoliday(holidays)))
        {
            date = date.AddDays(1);
        }

        return date;
    }

    /// <summary>
    /// Determines whether the specified date falls on a weekend (Saturday or Sunday).
    /// </summary>
    /// <param name="date">The date to check.</param>
    /// <returns>True if the date is a weekend day; otherwise, false.</returns>
    public static bool IsWeekend(this DateTime date) => date.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday;

    /// <summary>
    /// Determines whether the specified date falls on a weekday (Monday through Friday).
    /// </summary>
    /// <param name="date">The date to check.</param>
    /// <returns>True if the date is a weekday; otherwise, false.</returns>
    public static bool IsWeekday(this DateTime date) => !date.IsWeekend();

    /// <summary>
    /// Determines whether the specified date is a holiday.
    /// </summary>
    /// <remarks>Only the calendar date is compared; the time of day is ignored.</remarks>
    /// <param name="date">The date to check.</param>
    /// <param name="holidays">Optional set of holiday dates to skip. If null, it returns false.</param>
    /// <returns>True if the date is a holiday; otherwise, false.</returns>
    public static bool IsHoliday(this DateTime date, HashSet<DateTime>? holidays = null) =>
        holidays?.Any(holiday => holiday.Date == date.Date) ?? false;

    /// <summary>
    /// Determines whether the specified date is a working day (not a weekend or holiday).
    /// </summary>
    /// <param name="date">The date to check.</param>
    /// <param name="holidays">Optional set of holiday dates to skip. If null, only weekends are considered non-working days.</param>
    /// <returns>True if the date is a working day; otherwise, false.</returns>
    public static bool IsWorkingDay(this DateTime date, HashSet<DateTime>? holidays = null) =>
        !date.IsWeekend() && !date.IsHoliday(holidays);

    /// <summary>
    /// Adds the specified number of working days to the date.
    /// </summary>
    /// <param name="date">The starting date.</param>
    /// <param name="days">The number of working days to add.</param>
    /// <param name="holidays">Optional set of holiday dates to skip. If null, only weekends are considered non-working days.</param>
    /// <returns>A new date that adds the specified number of working days to the original date.</returns>
    public static DateTime AddWorkingDays(this DateTime date, int days, HashSet<DateTime>? holidays = null)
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
    public static DateTime RemoveWorkingDays(this DateTime date, int days, HashSet<DateTime>? holidays = null)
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
