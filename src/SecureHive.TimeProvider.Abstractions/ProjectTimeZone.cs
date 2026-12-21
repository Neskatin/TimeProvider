using TimeZoneConverter;

namespace SecureHive.TimeProvider.Abstractions;

/// <summary>
/// Provides project-specific time zone constants and information.
/// </summary>
/// <remarks>
/// This class defines and encapsulates the project-specific time zone, maintaining consistency
/// across all project-related date and time operations. It includes the associated time zone identifier
/// and the pre-configured <see cref="System.TimeZoneInfo"/> instance.
/// </remarks>
public static class ProjectTimeZone
{
    /// <summary>
    /// Represents the default identifier of the project's specific time zone.
    /// </summary>
    /// <remarks>
    /// The value is a constant string denoting the time zone identifier, typically used for
    /// configuring and handling date and time operations in the specified time zone.
    /// For example, "Europe/Zurich" represents the Central European Time Zone.
    /// </remarks>
    public const string DefaultTimeZone = "Europe/Zurich";

    private static TimeZoneInfo _timeZoneInfo = TZConvert.GetTimeZoneInfo(DefaultTimeZone);

    /// <summary>
    /// Gets the identifier of the project's configured time zone.
    /// </summary>
    public static string TimeZone => TimeZoneInfo.Id;

    /// <summary>
    /// Represents the project's specific time zone information as a <see cref="System.TimeZoneInfo"/> instance.
    /// </summary>
    /// <remarks>
    /// This field encapsulates the pre-configured time zone information based on the project's time zone identifier.
    /// It is primarily used for operations requiring detailed time zone metadata, such as converting
    /// or working with dates and times in the context of the project's local time zone.
    /// </remarks>
    public static TimeZoneInfo TimeZoneInfo => _timeZoneInfo;

    /// <summary>
    /// Updates the project's configured time zone.
    /// </summary>
    /// <param name="timeZone">The time zone identifier to use.</param>
    /// <returns>The configured <see cref="System.TimeZoneInfo"/> instance.</returns>
    /// <exception cref="ArgumentException">Thrown when the specified time zone identifier could not be found.</exception>
    public static TimeZoneInfo SetTimeZone(string timeZone)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(timeZone);

        try
        {
            var timeZoneInfo = TZConvert.GetTimeZoneInfo(timeZone);
            SetTimeZone(timeZoneInfo);

            return timeZoneInfo;
        }
        catch (Exception exception) when (exception is TimeZoneNotFoundException or InvalidTimeZoneException)
        {
            throw new ArgumentException($"The time zone {timeZone} could not be found.", nameof(timeZone), exception);
        }
    }

    /// <summary>
    /// Updates the project's configured time zone.
    /// </summary>
    /// <param name="timeZone">The time zone to use.</param>
    /// <returns>The configured <see cref="System.TimeZoneInfo"/> instance.</returns>
    public static TimeZoneInfo SetTimeZone(TimeZoneInfo timeZone)
    {
        ArgumentNullException.ThrowIfNull(timeZone);

        _timeZoneInfo = timeZone;

        return _timeZoneInfo;
    }
}
