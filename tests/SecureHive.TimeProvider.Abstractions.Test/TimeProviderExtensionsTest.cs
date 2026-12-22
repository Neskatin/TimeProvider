using Microsoft.Extensions.Time.Testing;

namespace SecureHive.TimeProvider.Abstractions.Test;

[TestSubject(typeof(TimeProviderExtensions))]
public class TimeProviderExtensionsTest
{
    private readonly System.TimeProvider _sut;
    private readonly FakeTimeProvider _fakeTimeProvider;

    public TimeProviderExtensionsTest()
    {
        _fakeTimeProvider = new();
        _sut = _fakeTimeProvider;
    }

    [Fact]
    public void GetLocalDate_WithUtcTimeZone_ReturnsCorrectDate()
    {
        // Arrange
        var fixedDate = new DateTimeOffset(2023, 10, 15, 14, 30, 45, TimeSpan.Zero);
        _fakeTimeProvider.SetLocalTimeZone(TimeZoneInfo.Utc);
        _fakeTimeProvider.SetUtcNow(fixedDate);

        // Act
        var result = _sut.GetLocalDate();

        // Assert
        Assert.Equal(new(2023, 10, 15), result);
    }

    [Fact]
    public void GetLocalTime_WithUtcTimeZone_ReturnsCorrectTime()
    {
        // Arrange
        var fixedDate = new DateTimeOffset(2023, 10, 15, 14, 30, 45, TimeSpan.Zero);
        _fakeTimeProvider.SetLocalTimeZone(TimeZoneInfo.Utc);
        _fakeTimeProvider.SetUtcNow(fixedDate);

        // Act
        var result = _sut.GetLocalTime();

        // Assert
        Assert.Equal(new(14, 30, 45), result);
    }

    [Fact]
    public void GetLocalDate_WithZurichSummerTimeZone_ReturnsCorrectDate()
    {
        // Arrange
        var fixedDate = new DateTimeOffset(2023, 7, 15, 12, 30, 45, TimeSpan.Zero);
        var zurichTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Europe/Zurich");
        _fakeTimeProvider.SetLocalTimeZone(zurichTimeZone);
        _fakeTimeProvider.SetUtcNow(fixedDate);

        // Act
        var result = _sut.GetLocalDate();

        // Assert
        // Zürich is UTC+2 in summer (CEST)
        Assert.Equal(new(2023, 7, 15), result);
    }

    [Fact]
    public void GetLocalTime_WithZurichSummerTimeZone_ReturnsCorrectTime()
    {
        // Arrange
        var fixedDate = new DateTimeOffset(2023, 7, 15, 12, 30, 45, TimeSpan.Zero);
        var zurichTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Europe/Zurich");
        _fakeTimeProvider.SetLocalTimeZone(zurichTimeZone);
        _fakeTimeProvider.SetUtcNow(fixedDate);

        // Act
        var result = _sut.GetLocalTime();

        // Assert
        // Zürich is UTC+2 in summer (CEST)
        Assert.Equal(new(14, 30, 45), result);
    }

    [Fact]
    public void GetLocalDate_WithZurichWinterTimeZone_ReturnsCorrectDate()
    {
        // Arrange
        var fixedDate = new DateTimeOffset(2023, 1, 15, 12, 30, 45, TimeSpan.Zero);
        var zurichTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Europe/Zurich");
        _fakeTimeProvider.SetLocalTimeZone(zurichTimeZone);
        _fakeTimeProvider.SetUtcNow(fixedDate);

        // Act
        var result = _sut.GetLocalDate();

        // Assert
        // Zürich is UTC+1 in winter (CET)
        Assert.Equal(new(2023, 1, 15), result);
    }

    [Fact]
    public void GetLocalTime_WithZurichWinterTimeZone_ReturnsCorrectTime()
    {
        // Arrange
        var fixedDate = new DateTimeOffset(2023, 1, 15, 12, 30, 45, TimeSpan.Zero);
        var zurichTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Europe/Zurich");
        _fakeTimeProvider.SetLocalTimeZone(zurichTimeZone);
        _fakeTimeProvider.SetUtcNow(fixedDate);

        // Act
        var result = _sut.GetLocalTime();

        // Assert
        // Zürich is UTC+1 in winter (CET)
        Assert.Equal(new(13, 30, 45), result);
    }
}
