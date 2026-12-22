namespace SecureHive.TimeProvider.Abstractions.Test;

[TestSubject(typeof(ProjectTimeZone))]
[Collection(ProjectTimeZoneCollection.Name)]
public class ProjectTimeZoneTest
{
    [Fact]
    public void TimeZone_Value_EqualToExpectedConstant()
    {
        // Arrange
        const string Expected = ProjectTimeZone.DefaultTimeZone;

        // Act
        var actual = ProjectTimeZone.TimeZone;

        // Assert
        Assert.Equal(Expected, actual);
    }

    [Fact]
    public void TimeZoneInfo_Value_MatchesTimeZoneConstant()
    {
        // Arrange
        var expected = TimeZoneInfo.FindSystemTimeZoneById("Europe/Zurich");

        // Act
        var actual = ProjectTimeZone.TimeZoneInfo;

        // Assert
        Assert.Equal(expected.Id, actual.Id);
        Assert.Equal(expected.DisplayName, actual.DisplayName);
        Assert.Equal(expected.BaseUtcOffset, actual.BaseUtcOffset);
    }

    [Theory]
    [InlineData("Europe/Zurich")]
    [InlineData("W. Europe Standard Time")]
    public void SetTimeZone_IanaOrWindowsId_ReturnsZurichOffsets(string timeZoneId)
    {
        try
        {
            // Arrange
            var winterUtc = new DateTimeOffset(2026, 1, 15, 12, 0, 0, TimeSpan.Zero);
            var summerUtc = new DateTimeOffset(2026, 7, 15, 12, 0, 0, TimeSpan.Zero);

            // Act
            var result = ProjectTimeZone.SetTimeZone(timeZoneId);

            // Assert
            Assert.Same(result, ProjectTimeZone.TimeZoneInfo);
            Assert.Equal(TimeSpan.FromHours(1), result.GetUtcOffset(winterUtc));
            Assert.Equal(TimeSpan.FromHours(2), result.GetUtcOffset(summerUtc));
        }
        finally
        {
            ProjectTimeZone.SetTimeZone(ProjectTimeZone.DefaultTimeZone);
        }
    }

    [Theory]
    [InlineData("America/New_York", "Eastern Standard Time")]
    [InlineData("Asia/Tokyo", "Tokyo Standard Time")]
    [InlineData("Australia/Sydney", "AUS Eastern Standard Time")]
    public void SetTimeZone_IanaAndWindowsIdOfSameZone_ReturnEquivalentTimeZones(string ianaId, string windowsId)
    {
        try
        {
            // Arrange
            var winterUtc = new DateTimeOffset(2026, 1, 15, 12, 0, 0, TimeSpan.Zero);
            var summerUtc = new DateTimeOffset(2026, 7, 15, 12, 0, 0, TimeSpan.Zero);

            // Act
            var fromIana = ProjectTimeZone.SetTimeZone(ianaId);
            var fromWindows = ProjectTimeZone.SetTimeZone(windowsId);

            // Assert
            Assert.Equal(fromIana.BaseUtcOffset, fromWindows.BaseUtcOffset);
            Assert.Equal(fromIana.GetUtcOffset(winterUtc), fromWindows.GetUtcOffset(winterUtc));
            Assert.Equal(fromIana.GetUtcOffset(summerUtc), fromWindows.GetUtcOffset(summerUtc));
        }
        finally
        {
            ProjectTimeZone.SetTimeZone(ProjectTimeZone.DefaultTimeZone);
        }
    }

    [Fact]
    public void SetTimeZone_UnknownId_ThrowsArgumentException()
    {
        // Arrange
        const string UnknownTimeZoneId = "Invalid/Time_Zone";
        var before = ProjectTimeZone.TimeZoneInfo;

        // Act
        var exception = Assert.Throws<ArgumentException>(() => ProjectTimeZone.SetTimeZone(UnknownTimeZoneId));

        // Assert
        Assert.Equal("timeZone", exception.ParamName);
        Assert.IsType<TimeZoneNotFoundException>(exception.InnerException);
        Assert.Same(before, ProjectTimeZone.TimeZoneInfo);
    }
}
