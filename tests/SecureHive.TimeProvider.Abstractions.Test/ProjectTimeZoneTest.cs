using TimeZoneConverter;

namespace SecureHive.TimeProvider.Abstractions.Test;

[TestSubject(typeof(ProjectTimeZone))]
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
        var expected = TZConvert.GetTimeZoneInfo("Europe/Zurich");

        // Act
        var actual = ProjectTimeZone.TimeZoneInfo;

        // Assert
        Assert.Equal(expected.Id, actual.Id);
        Assert.Equal(expected.DisplayName, actual.DisplayName);
        Assert.Equal(expected.BaseUtcOffset, actual.BaseUtcOffset);
    }
}
