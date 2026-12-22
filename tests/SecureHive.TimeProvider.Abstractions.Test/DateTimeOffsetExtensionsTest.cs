namespace SecureHive.TimeProvider.Abstractions.Test;

[TestSubject(typeof(DateTimeOffsetExtensions))]
public class DateTimeOffsetExtensionsTest
{
    [Fact]
    public void ToDateOnly_WithDateTime_ReturnsCorrectDateOnly()
    {
        // Arrange
        var dateTime = new DateTimeOffset(2023, 5, 15, 10, 30, 45, TimeSpan.Zero);

        // Act
        var result = dateTime.ToDateOnly();

        // Assert
        Assert.Equal(new(2023, 5, 15), result);
    }

    [Fact]
    public void ToTimeOnly_WithDateTime_ReturnsCorrectTimeOnly()
    {
        // Arrange
        var dateTime = new DateTimeOffset(2023, 5, 15, 10, 30, 45, TimeSpan.Zero);

        // Act
        var result = dateTime.ToTimeOnly();

        // Assert
        Assert.Equal(new(10, 30, 45), result);
    }

    [Fact]
    public void ToProjectTimeZone_WithZurichSummerTimeZoneUtcDateTime_ReturnsDateTimeWithProjectOffset()
    {
        // Arrange
        var utcDateTime = new DateTimeOffset(2023, 7, 15, 10, 30, 45, TimeSpan.Zero);
        var expectedDateTime = new DateTime(2023, 7, 15, 12, 30, 45);

        // Act
        var result = utcDateTime.ToProjectTimeZone();

        // Assert
        // Zürich is UTC+2 in summer (CEST)
        Assert.Equal(TimeSpan.FromHours(2), result.Offset);
        Assert.Equal(expectedDateTime, result.DateTime);
    }

    [Fact]
    public void ToProjectTimeZone_WithZurichWinterTimeZoneUtcDateTime_ReturnsDateTimeWithProjectOffset()
    {
        // Arrange
        var utcDateTime = new DateTimeOffset(2023, 1, 15, 10, 30, 45, TimeSpan.Zero);
        var expectedDateTime = new DateTime(2023, 1, 15, 11, 30, 45);

        // Act
        var result = utcDateTime.ToProjectTimeZone();

        // Assert
        // Zürich is UTC+1 in winter (CET)
        Assert.Equal(TimeSpan.FromHours(1), result.Offset);
        Assert.Equal(expectedDateTime, result.DateTime);
    }

    [Fact]
    public void ToProjectDate_WithZurichSummerTimeZoneUtcDateTime_ReturnsCorrectProjectDate()
    {
        // Arrange
        var utcDateTime = new DateTimeOffset(2023, 7, 15, 12, 30, 45, TimeSpan.Zero);
        var expectedDate = new DateOnly(2023, 7, 15);

        // Act
        var result = utcDateTime.ToProjectDate();

        // Assert
        // Zürich is UTC+2 in summer (CEST)
        Assert.Equal(expectedDate, result);
    }

    [Fact]
    public void ToProjectDate_WithZurichWinterTimeZoneUtcDateTime_ReturnsCorrectProjectDate()
    {
        // Arrange
        var utcDateTime = new DateTimeOffset(2023, 1, 15, 12, 30, 45, TimeSpan.Zero);
        var expectedDate = new DateOnly(2023, 1, 15);

        // Act
        var result = utcDateTime.ToProjectDate();

        // Assert
        // Zürich is UTC+1 in winter (CET)
        Assert.Equal(expectedDate, result);
    }

    [Fact]
    public void ToProjectTime_WithZurichSummerTimeZoneUtcDateTime_ReturnsCorrectProjectTime()
    {
        // Arrange
        var utcDateTime = new DateTimeOffset(2023, 7, 15, 12, 30, 45, TimeSpan.Zero);
        var expectedTime = new TimeOnly(14, 30, 45);

        // Act
        var result = utcDateTime.ToProjectTime();

        // Assert
        // Zürich is UTC+2 in summer (CEST)
        Assert.Equal(expectedTime, result);
    }

    [Fact]
    public void ToProjectTime_WithZurichWinterTimeZoneUtcDateTime_ReturnsCorrectProjectTime()
    {
        // Arrange
        var utcDateTime = new DateTimeOffset(2023, 1, 15, 12, 30, 45, TimeSpan.Zero);
        var expectedTime = new TimeOnly(13, 30, 45);

        // Act
        var result = utcDateTime.ToProjectTime();

        // Assert
        // Zürich is UTC+1 in winter (CET)
        Assert.Equal(expectedTime, result);
    }

    [Fact]
    public void IsWeekend_OnSaturday_ReturnsTrue()
    {
        // Arrange
        var saturday = new DateTimeOffset(2023, 1, 7, 10, 0, 0, TimeSpan.Zero);

        // Act
        var result = saturday.IsWeekend();

        // Assert
        Assert.True(result);
    }

    [Fact]
    public void IsWeekend_OnSunday_ReturnsTrue()
    {
        // Arrange
        var sunday = new DateTimeOffset(2023, 1, 8, 10, 0, 0, TimeSpan.Zero);

        // Act
        var result = sunday.IsWeekend();

        // Assert
        Assert.True(result);
    }

    [Fact]
    public void IsWeekend_OnWeekday_ReturnsFalse()
    {
        // Arrange
        var monday = new DateTimeOffset(2023, 1, 2, 10, 0, 0, TimeSpan.Zero);

        // Act
        var result = monday.IsWeekend();

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void IsWeekday_OnWeekday_ReturnsTrue()
    {
        // Arrange
        var wednesday = new DateTimeOffset(2023, 1, 4, 10, 0, 0, TimeSpan.Zero);

        // Act
        var result = wednesday.IsWeekday();

        // Assert
        Assert.True(result);
    }

    [Fact]
    public void IsWeekday_OnWeekend_ReturnsFalse()
    {
        // Arrange
        var saturday = new DateTimeOffset(2023, 1, 7, 10, 0, 0, TimeSpan.Zero);

        // Act
        var result = saturday.IsWeekday();

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void IsHoliday_DateInHolidaySet_ReturnsTrue()
    {
        // Arrange
        var holiday = new DateTimeOffset(2023, 1, 2, 10, 0, 0, TimeSpan.Zero);
        var holidays = new HashSet<DateTimeOffset> { holiday };

        // Act
        var result = holiday.IsHoliday(holidays);

        // Assert
        Assert.True(result);
    }

    [Fact]
    public void IsHoliday_HolidayAtDifferentTimeOfDay_ReturnsTrue()
    {
        // Arrange
        var date = new DateTimeOffset(2026, 12, 25, 15, 0, 0, TimeSpan.FromHours(1));
        var holidays = new HashSet<DateTimeOffset> { new(2026, 12, 25, 0, 0, 0, TimeSpan.FromHours(1)) }; // Friday

        // Act
        var result = date.IsHoliday(holidays);

        // Assert
        Assert.True(result);
    }

    [Fact]
    public void IsHoliday_SameCalendarDateInDifferentOffset_ReturnsTrue()
    {
        // Arrange
        var date = new DateTimeOffset(2026, 12, 25, 23, 30, 0, TimeSpan.Zero);
        var holidays = new HashSet<DateTimeOffset> { new(2026, 12, 25, 0, 0, 0, TimeSpan.FromHours(1)) };

        // Act
        var result = date.IsHoliday(holidays);

        // Assert
        Assert.True(result);
    }

    [Fact]
    public void NextWorkingDay_HolidayAtDifferentTimeOfDay_SkipsHoliday()
    {
        // Arrange
        var date = new DateTimeOffset(2026, 12, 24, 15, 0, 0, TimeSpan.FromHours(1));
        var holidays = new HashSet<DateTimeOffset> { new(2026, 12, 25, 0, 0, 0, TimeSpan.FromHours(1)) }; // Friday

        // Act
        var result = date.NextWorkingDay(holidays);

        // Assert
        Assert.Equal(new(2026, 12, 28, 15, 0, 0, TimeSpan.FromHours(1)), result);
    }

    [Fact]
    public void AddWorkingDays_HolidayAtDifferentTimeOfDay_SkipsHoliday()
    {
        // Arrange
        var date = new DateTimeOffset(2026, 12, 24, 15, 0, 0, TimeSpan.FromHours(1));
        var holidays = new HashSet<DateTimeOffset> { new(2026, 12, 25, 0, 0, 0, TimeSpan.FromHours(1)) }; // Friday

        // Act
        var result = date.AddWorkingDays(1, holidays);

        // Assert
        Assert.Equal(new(2026, 12, 28, 15, 0, 0, TimeSpan.FromHours(1)), result);
    }

    [Fact]
    public void RemoveWorkingDays_HolidayAtDifferentTimeOfDay_SkipsHoliday()
    {
        // Arrange
        var date = new DateTimeOffset(2026, 12, 28, 15, 0, 0, TimeSpan.FromHours(1));
        var holidays = new HashSet<DateTimeOffset> { new(2026, 12, 25, 0, 0, 0, TimeSpan.FromHours(1)) }; // Friday

        // Act
        var result = date.RemoveWorkingDays(1, holidays);

        // Assert
        Assert.Equal(new(2026, 12, 24, 15, 0, 0, TimeSpan.FromHours(1)), result);
    }

    [Fact]
    public void IsHoliday_DateNotInHolidaySet_ReturnsFalse()
    {
        // Arrange
        var date = new DateTimeOffset(2023, 1, 3, 10, 0, 0, TimeSpan.Zero);
        var holidays = new HashSet<DateTimeOffset> { new(2023, 1, 2, 10, 0, 0, TimeSpan.Zero) };

        // Act
        var result = date.IsHoliday(holidays);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void IsHoliday_HolidaysNull_ReturnsFalse()
    {
        // Arrange
        var date = new DateTimeOffset(2023, 1, 2, 10, 0, 0, TimeSpan.Zero);

        // Act
        var result = date.IsHoliday();

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void IsWorkingDay_WeekdayNotHoliday_ReturnsTrue()
    {
        // Arrange
        var date = new DateTimeOffset(2023, 1, 3, 10, 0, 0, TimeSpan.Zero); // Tuesday
        var holidays = new HashSet<DateTimeOffset> { new(2023, 1, 2, 10, 0, 0, TimeSpan.Zero) };

        // Act
        var result = date.IsWorkingDay(holidays);

        // Assert
        Assert.True(result);
    }

    [Fact]
    public void IsWorkingDay_Weekend_ReturnsFalse()
    {
        // Arrange
        var date = new DateTimeOffset(2023, 1, 7, 10, 0, 0, TimeSpan.Zero); // Saturday
        var holidays = new HashSet<DateTimeOffset> { new(2023, 1, 2, 10, 0, 0, TimeSpan.Zero) };

        // Act
        var result = date.IsWorkingDay(holidays);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void IsWorkingDay_WeekdayHoliday_ReturnsFalse()
    {
        // Arrange
        var date = new DateTimeOffset(2023, 1, 3, 10, 0, 0, TimeSpan.Zero); // Tuesday
        var holidays = new HashSet<DateTimeOffset> { date };

        // Act
        var result = date.IsWorkingDay(holidays);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void NextWorkingDay_FromWeekday_ReturnsNextDay()
    {
        // Arrange
        var tuesday = new DateTimeOffset(2023, 1, 3, 10, 0, 0, TimeSpan.Zero);

        // Act
        var result = tuesday.NextWorkingDay();

        // Assert
        Assert.Equal(new(2023, 1, 4, 10, 0, 0, TimeSpan.Zero), result); // Wednesday
    }

    [Fact]
    public void NextWorkingDay_FromFriday_ReturnsMonday()
    {
        // Arrange
        var friday = new DateTimeOffset(2023, 1, 6, 10, 0, 0, TimeSpan.Zero);

        // Act
        var result = friday.NextWorkingDay();

        // Assert
        Assert.Equal(new(2023, 1, 9, 10, 0, 0, TimeSpan.Zero), result); // Monday
    }

    [Fact]
    public void NextWorkingDay_FromSaturday_ReturnsMonday()
    {
        // Arrange
        var saturday = new DateTimeOffset(2023, 1, 7, 10, 0, 0, TimeSpan.Zero);

        // Act
        var result = saturday.NextWorkingDay();

        // Assert
        Assert.Equal(new(2023, 1, 9, 10, 0, 0, TimeSpan.Zero), result); // Monday
    }

    [Fact]
    public void NextWorkingDay_FromSunday_ReturnsMonday()
    {
        // Arrange
        var sunday = new DateTimeOffset(2023, 1, 8, 10, 0, 0, TimeSpan.Zero);

        // Act
        var result = sunday.NextWorkingDay();

        // Assert
        Assert.Equal(new(2023, 1, 9, 10, 0, 0, TimeSpan.Zero), result); // Monday
    }

    [Fact]
    public void NextWorkingDay_WeekdayWithHoliday_SkipsHoliday()
    {
        // Arrange
        var tuesday = new DateTimeOffset(2023, 1, 3, 10, 0, 0, TimeSpan.Zero);
        var holidays = new HashSet<DateTimeOffset> { new(2023, 1, 4, 10, 0, 0, TimeSpan.Zero) }; // Wednesday is a holiday

        // Act
        var result = tuesday.NextWorkingDay(holidays);

        // Assert
        Assert.Equal(new(2023, 1, 5, 10, 0, 0, TimeSpan.Zero), result); // Thursday
    }

    [Fact]
    public void NextWorkingDay_MultipleConsecutiveHolidays_SkipsAll()
    {
        // Arrange
        var monday = new DateTimeOffset(2023, 1, 2, 10, 0, 0, TimeSpan.Zero);
        var holidays = new HashSet<DateTimeOffset>
        {
            new(2023, 1, 3, 10, 0, 0, TimeSpan.Zero), // Tuesday
            new(2023, 1, 4, 10, 0, 0, TimeSpan.Zero), // Wednesday
            new(2023, 1, 5, 10, 0, 0, TimeSpan.Zero), // Thursday
        };

        // Act
        var result = monday.NextWorkingDay(holidays);

        // Assert
        Assert.Equal(new(2023, 1, 6, 10, 0, 0, TimeSpan.Zero), result); // Friday
    }

    [Fact]
    public void AddWorkingDays_ZeroDays_ReturnsSameDate()
    {
        // Arrange
        var date = new DateTimeOffset(2023, 1, 3, 10, 0, 0, TimeSpan.Zero); // Tuesday

        // Act
        var result = date.AddWorkingDays(0);

        // Assert
        Assert.Equal(date, result);
    }

    [Fact]
    public void AddWorkingDays_OneDayFromWeekday_ReturnsNextWeekday()
    {
        // Arrange
        var tuesday = new DateTimeOffset(2023, 1, 3, 10, 0, 0, TimeSpan.Zero);

        // Act
        var result = tuesday.AddWorkingDays(1);

        // Assert
        Assert.Equal(new(2023, 1, 4, 10, 0, 0, TimeSpan.Zero), result); // Wednesday
    }

    [Fact]
    public void AddWorkingDays_OneWeek_ReturnsCorrectDate()
    {
        // Arrange
        var monday = new DateTimeOffset(2023, 1, 2, 10, 0, 0, TimeSpan.Zero);

        // Act
        var result = monday.AddWorkingDays(5); // One work week

        // Assert
        Assert.Equal(new(2023, 1, 9, 10, 0, 0, TimeSpan.Zero), result); // Next Monday
    }

    [Fact]
    public void AddWorkingDays_SpanningWeekend_SkipsWeekend()
    {
        // Arrange
        var friday = new DateTimeOffset(2023, 1, 6, 10, 0, 0, TimeSpan.Zero);

        // Act
        var result = friday.AddWorkingDays(1);

        // Assert
        Assert.Equal(new(2023, 1, 9, 10, 0, 0, TimeSpan.Zero), result); // Monday
    }

    [Fact]
    public void AddWorkingDays_WithHolidays_SkipsHolidays()
    {
        // Arrange
        var monday = new DateTimeOffset(2023, 1, 2, 10, 0, 0, TimeSpan.Zero);
        var holidays = new HashSet<DateTimeOffset>
        {
            new(2023, 1, 3, 10, 0, 0, TimeSpan.Zero), // Tuesday is a holiday
            new(2023, 1, 6, 10, 0, 0, TimeSpan.Zero), // Friday is a holiday
        };

        // Act
        var result = monday.AddWorkingDays(3, holidays);

        // Assert
        Assert.Equal(new(2023, 1, 9, 10, 0, 0, TimeSpan.Zero), result); // Monday
    }

    [Fact]
    public void RemoveWorkingDays_ZeroDays_ReturnsSameDate()
    {
        // Arrange
        var date = new DateTimeOffset(2023, 1, 3, 10, 0, 0, TimeSpan.Zero); // Tuesday

        // Act
        var result = date.RemoveWorkingDays(0);

        // Assert
        Assert.Equal(date, result);
    }

    [Fact]
    public void RemoveWorkingDays_OneDayFromWeekday_ReturnsPreviousWeekday()
    {
        // Arrange
        var tuesday = new DateTimeOffset(2023, 1, 3, 10, 0, 0, TimeSpan.Zero);

        // Act
        var result = tuesday.RemoveWorkingDays(1);

        // Assert
        Assert.Equal(new(2023, 1, 2, 10, 0, 0, TimeSpan.Zero), result); // Monday
    }

    [Fact]
    public void RemoveWorkingDays_OneWeek_ReturnsCorrectDate()
    {
        // Arrange
        var monday = new DateTimeOffset(2023, 1, 9, 10, 0, 0, TimeSpan.Zero);

        // Act
        var result = monday.RemoveWorkingDays(5); // One work week

        // Assert
        Assert.Equal(new(2023, 1, 2, 10, 0, 0, TimeSpan.Zero), result); // Previous Monday
    }

    [Fact]
    public void RemoveWorkingDays_SpanningWeekend_SkipsWeekend()
    {
        // Arrange
        var monday = new DateTimeOffset(2023, 1, 9, 10, 0, 0, TimeSpan.Zero);

        // Act
        var result = monday.RemoveWorkingDays(1);

        // Assert
        Assert.Equal(new(2023, 1, 6, 10, 0, 0, TimeSpan.Zero), result); // Friday
    }

    [Fact]
    public void RemoveWorkingDays_WithHolidays_SkipsHolidays()
    {
        // Arrange
        var wednesday = new DateTimeOffset(2023, 1, 11, 10, 0, 0, TimeSpan.Zero);
        var holidays = new HashSet<DateTimeOffset>
        {
            new(2023, 1, 9, 10, 0, 0, TimeSpan.Zero), // Monday is a holiday
            new(2023, 1, 6, 10, 0, 0, TimeSpan.Zero), // Friday is a holiday
        };

        // Act
        var result = wednesday.RemoveWorkingDays(3, holidays);

        // Assert
        Assert.Equal(new(2023, 1, 4, 10, 0, 0, TimeSpan.Zero), result); // Wednesday
    }
}
