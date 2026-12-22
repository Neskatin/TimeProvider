using SecureHive.TimeProvider.Abstractions;

namespace SecureHive.TimeProvider;

/// <summary>
/// Provides a project-specific implementation of <see cref="System.TimeProvider"/> that uses a configurable time zone.
/// </summary>
/// <remarks>
/// This class is intended to supply a time provider specific to the project's configured time zone.
/// It ensures consistency for applications that rely on a common time zone.
/// </remarks>
public sealed class ProjectTimeProvider(TimeZoneInfo timeZone) : System.TimeProvider
{
    /// <summary>
    /// Gets the instance of <see cref="System.TimeProvider"/> configured to use the project's specific time zone.
    /// </summary>
    /// <remarks>
    /// The property provides a pre-configured <see cref="System.TimeProvider"/> instance initialized with the
    /// project's designated time zone, which is defined in <see cref="ProjectTimeZone"/>.
    /// This ensures consistency for time-related operations within the project.
    /// </remarks>
    public static System.TimeProvider Project => new ProjectTimeProvider(ProjectTimeZone.TimeZoneInfo);

    /// <inheritdoc cref="System.TimeProvider.LocalTimeZone"/>
    public override TimeZoneInfo LocalTimeZone { get; } = timeZone;
}
