namespace SecureHive.TimeProvider.Abstractions.Test;

/// <summary>
/// Runs tests that change the static <see cref="ProjectTimeZone"/> without parallelization,
/// so they do not interfere with tests that depend on the default project time zone.
/// </summary>
[CollectionDefinition(Name, DisableParallelization = true)]
public sealed class ProjectTimeZoneCollection
{
    public const string Name = nameof(ProjectTimeZoneCollection);
}
