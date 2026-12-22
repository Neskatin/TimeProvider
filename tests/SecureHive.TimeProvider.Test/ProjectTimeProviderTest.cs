using Microsoft.Extensions.DependencyInjection;
using SecureHive.TimeProvider.Abstractions;

namespace SecureHive.TimeProvider.Test;

[TestSubject(typeof(ProjectTimeProvider))]
public class ProjectTimeProviderTest
{
    private readonly ProjectTimeProvider _sut;
    private readonly TimeZoneInfo _timeZone;

    public ProjectTimeProviderTest()
    {
        _timeZone = TimeZoneInfo.FindSystemTimeZoneById("Europe/Zurich");
        _sut = new(_timeZone);
    }

    [Fact]
    public void LocalTimeZone_WithCustomTimeZone_ReturnsConfiguredTimeZone()
    {
        // Act
        var result = _sut.LocalTimeZone;

        // Assert
        Assert.Equal(_timeZone, result);
    }

    [Fact]
    public void Project_WithDefaultTimeZone_ReturnsInstanceWithProjectTimeZone()
    {
        // Act
        var projectProvider = ProjectTimeProvider.Project;

        // Assert
        Assert.NotNull(projectProvider);
        Assert.IsType<ProjectTimeProvider>(projectProvider);
        Assert.Equal(ProjectTimeZone.TimeZoneInfo, ((ProjectTimeProvider)projectProvider).LocalTimeZone);
    }

    [Fact]
    public void Project_WithUpdatedTimeZone_ReturnsInstanceWithUpdatedProjectTimeZone()
    {
        try
        {
            // Arrange
            var utcTimeZone = TimeZoneInfo.Utc;
            ProjectTimeZone.SetTimeZone(utcTimeZone);

            // Act
            var projectProvider = ProjectTimeProvider.Project;

            // Assert
            Assert.Equal(utcTimeZone, ((ProjectTimeProvider)projectProvider).LocalTimeZone);
        }
        finally
        {
            ProjectTimeZone.SetTimeZone(ProjectTimeZone.DefaultTimeZone);
        }
    }

    [Fact]
    public void AddProjectTimeProvider_WithCustomTimeZone_SetsProjectTimeZone()
    {
        try
        {
            // Arrange
            var services = new ServiceCollection();

            // Act
            services.AddProjectTimeProvider(TimeZoneInfo.Utc);

            // Assert
            Assert.Equal(TimeZoneInfo.Utc, ProjectTimeZone.TimeZoneInfo);
        }
        finally
        {
            ProjectTimeZone.SetTimeZone(ProjectTimeZone.DefaultTimeZone);
        }
    }

    [Fact]
    public void AddProjectTimeProvider_WithCustomTimeZoneId_SetsProjectTimeZone()
    {
        try
        {
            // Arrange
            var services = new ServiceCollection();

            // Act
            services.AddProjectTimeProvider("UTC");

            // Assert
            Assert.Equal(TimeZoneInfo.Utc, ProjectTimeZone.TimeZoneInfo);
        }
        finally
        {
            ProjectTimeZone.SetTimeZone(ProjectTimeZone.DefaultTimeZone);
        }
    }

    [Fact]
    public void GetLocalNow_WithCustomTimeZone_ReturnsDateTimeOffsetInConfiguredTimeZone()
    {
        // Act
        var result = _sut.GetLocalNow();

        // Assert
        Assert.Equal(_timeZone.GetUtcOffset(DateTime.UtcNow), result.Offset);
    }
}
