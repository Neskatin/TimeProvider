using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using SecureHive.TimeProvider.Abstractions;

namespace SecureHive.TimeProvider;

public static class ProjectTimeProviderExtensions
{
    /// <summary>
    /// Adds the default <see cref="ProjectTimeProvider"/> to the service collection with the project-specific time zone.
    /// </summary>
    /// <param name="services">The <see cref="IServiceCollection"/> to add the service to.</param>
    /// <returns>The updated <see cref="IServiceCollection"/> to allow for method chaining.</returns>
    public static IServiceCollection AddProjectTimeProvider(this IServiceCollection services)
    {
        services.AddProjectTimeProvider(ProjectTimeZone.TimeZoneInfo);

        return services;
    }

    /// <summary>
    /// Adds the default <see cref="ProjectTimeProvider"/> to the service collection with the specified time zone identifier.
    /// </summary>
    /// <param name="services">The <see cref="IServiceCollection"/> to add the service to.</param>
    /// <param name="timeZone">The time zone identifier to be used by the <see cref="ProjectTimeProvider"/>. Must correspond to a valid system time zone.</param>
    /// <returns>The updated <see cref="IServiceCollection"/> to allow for method chaining.</returns>
    /// <exception cref="ArgumentException">Thrown when the specified time zone identifier could not be found.</exception>
    public static IServiceCollection AddProjectTimeProvider(this IServiceCollection services, string timeZone)
    {
        var foundTimeZone = ProjectTimeZone.SetTimeZone(timeZone);

        services.AddProjectTimeProvider(foundTimeZone);

        return services;
    }

    /// <summary>
    /// Adds a <see cref="ProjectTimeProvider"/> service to the provided <see cref="IServiceCollection"/> with the specified time zone configuration.
    /// </summary>
    /// <param name="services">The <see cref="IServiceCollection"/> to which the <see cref="ProjectTimeProvider"/> will be added.</param>
    /// <param name="timeZone">A <see cref="TimeZoneInfo"/> instance representing the time zone to be used by the <see cref="ProjectTimeProvider"/>.</param>
    /// <returns>An <see cref="IServiceCollection"/> that includes the added <see cref="ProjectTimeProvider"/> service.</returns>
    public static IServiceCollection AddProjectTimeProvider(this IServiceCollection services, TimeZoneInfo timeZone)
    {
        ProjectTimeZone.SetTimeZone(timeZone);
        services.AddSingleton<System.TimeProvider>(new ProjectTimeProvider(timeZone));

        return services;
    }

    /// <summary>
    /// Try to add the default <see cref="ProjectTimeProvider"/> to the service collection with the project-specific time zone.
    /// </summary>
    /// <param name="services">The <see cref="IServiceCollection"/> to add the service to.</param>
    /// <returns>The updated <see cref="IServiceCollection"/> to allow for method chaining.</returns>
    public static IServiceCollection TryAddProjectTimeProvider(this IServiceCollection services)
    {
        services.TryAddProjectTimeProvider(ProjectTimeZone.TimeZoneInfo);

        return services;
    }

    /// <summary>
    /// Try to add the default <see cref="ProjectTimeProvider"/> to the service collection with the specified time zone identifier.
    /// </summary>
    /// <param name="services">The <see cref="IServiceCollection"/> to add the service to.</param>
    /// <param name="timeZone">The time zone identifier to be used by the <see cref="ProjectTimeProvider"/>. Must correspond to a valid system time zone.</param>
    /// <returns>The updated <see cref="IServiceCollection"/> to allow for method chaining.</returns>
    /// <exception cref="ArgumentException">Thrown when the specified time zone identifier could not be found.</exception>
    public static IServiceCollection TryAddProjectTimeProvider(this IServiceCollection services, string timeZone)
    {
        if (services.Any(serviceDescriptor => serviceDescriptor.ServiceType == typeof(System.TimeProvider)))
            return services;

        var foundTimeZone = ProjectTimeZone.SetTimeZone(timeZone);
        services.TryAddProjectTimeProvider(foundTimeZone);

        return services;
    }

    /// <summary>
    /// Try to add a <see cref="ProjectTimeProvider"/> service to the provided <see cref="IServiceCollection"/> with the specified time zone configuration.
    /// </summary>
    /// <param name="services">The <see cref="IServiceCollection"/> to which the <see cref="ProjectTimeProvider"/> will be added.</param>
    /// <param name="timeZone">A <see cref="TimeZoneInfo"/> instance representing the time zone to be used by the <see cref="ProjectTimeProvider"/>.</param>
    /// <returns>An <see cref="IServiceCollection"/> that includes the added <see cref="ProjectTimeProvider"/> service.</returns>
    public static IServiceCollection TryAddProjectTimeProvider(this IServiceCollection services, TimeZoneInfo timeZone)
    {
        if (services.Any(serviceDescriptor => serviceDescriptor.ServiceType == typeof(System.TimeProvider)))
            return services;

        ProjectTimeZone.SetTimeZone(timeZone);
        services.TryAddSingleton<System.TimeProvider>(new ProjectTimeProvider(timeZone));

        return services;
    }
}
