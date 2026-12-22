namespace SecureHive.TimeProvider.Abstractions;

public static class TimeProviderExtensions
{
    /// <summary>
    /// Retrieves the current local date based on the provided <see cref="System.TimeProvider"/> instance.
    /// </summary>
    /// <param name="timeProvider">The <see cref="System.TimeProvider"/> used to determine the current local date.</param>
    /// <returns>A <see cref="DateOnly"/> instance representing the current local date.</returns>
    public static DateOnly GetLocalDate(this System.TimeProvider timeProvider) => timeProvider.GetLocalNow().ToDateOnly();

    /// <summary>
    /// Retrieves the current local time based on the provided <see cref="System.TimeProvider"/> instance.
    /// </summary>
    /// <param name="timeProvider">The <see cref="System.TimeProvider"/> used to determine the current local time.</param>
    /// <returns>A <see cref="TimeOnly"/> instance representing the current local time.</returns>
    public static TimeOnly GetLocalTime(this System.TimeProvider timeProvider) => timeProvider.GetLocalNow().ToTimeOnly();
}

