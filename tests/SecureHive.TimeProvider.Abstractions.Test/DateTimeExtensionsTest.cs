namespace SecureHive.TimeProvider.Abstractions.Test;

[TestSubject(typeof(DateTimeExtensions))]
public class DateTimeExtensionsTest
{
    [Fact]
    public void ToDateOnly_WithDateTime_ReturnsDatePortion()
    {
        // Arrange
        var testDateTime = new DateTime(2023, 11, 15, 14, 30, 45);
        var expected = new DateOnly(2023, 11, 15);

        // Act
        var result = testDateTime.ToDateOnly();

        // Assert
        Assert.Equal(expected, result);
    }

    [Fact]
    public void ToDateOnly_WithMinDate_ReturnsMinDateOnly()
    {
        // Arrange
        var testDateTime = DateTime.MinValue;
        var expected = DateOnly.MinValue;

        // Act
        var result = testDateTime.ToDateOnly();

        // Assert
        Assert.Equal(expected, result);
    }

    [Fact]
    public void ToDateOnly_WithMaxDate_ReturnsMaxDateOnly()
    {
        // Arrange
        var testDateTime = DateTime.MaxValue;
        var expected = DateOnly.MaxValue;

        // Act
        var result = testDateTime.ToDateOnly();

        // Assert
        Assert.Equal(expected, result);
    }

    [Fact]
    public void ToTimeOnly_WithDateTime_ReturnsTimePortion()
    {
        // Arrange
        var testDateTime = new DateTime(2023, 11, 15, 14, 30, 45);
        var expected = new TimeOnly(14, 30, 45);

        // Act
        var result = testDateTime.ToTimeOnly();

        // Assert
        Assert.Equal(expected, result);
    }

    [Fact]
    public void ToTimeOnly_WithMinDate_ReturnsZeroTime()
    {
        // Arrange
        var testDateTime = DateTime.MinValue;
        var expected = TimeOnly.MinValue;

        // Act
        var result = testDateTime.ToTimeOnly();

        // Assert
        Assert.Equal(expected, result);
    }

    [Fact]
    public void ToTimeOnly_WithMaxDate_ReturnsMaxTimeOnly()
    {
        // Arrange
        var testDateTime = DateTime.MaxValue;
        var expected = TimeOnly.MaxValue;

        // Act
        var result = testDateTime.ToTimeOnly();

        // Assert
        Assert.Equal(expected, result);
    }

    [Fact]
    public void IsWeekend_OnSaturday_ReturnsTrue()
    {
        // Arrange
        var saturday = new DateTime(2023, 1, 7);

        // Act
        var result = saturday.IsWeekend();

        // Assert
        Assert.True(result);
    }

    [Fact]
    public void IsWeekend_OnSunday_ReturnsTrue()
    {
        // Arrange
        var sunday = new DateTime(2023, 1, 8);

        // Act
        var result = sunday.IsWeekend();

        // Assert
        Assert.True(result);
    }

    [Fact]
    public void IsWeekend_OnWeekday_ReturnsFalse()
    {
        // Arrange
        var monday = new DateTime(2023, 1, 2);

        // Act
        var result = monday.IsWeekend();

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void IsWeekday_OnWeekday_ReturnsTrue()
    {
        // Arrange
        var wednesday = new DateTime(2023, 1, 4);

        // Act
        var result = wednesday.IsWeekday();

        // Assert
        Assert.True(result);
    }

    [Fact]
    public void IsWeekday_OnWeekend_ReturnsFalse()
    {
        // Arrange
        var saturday = new DateTime(2023, 1, 7);

        // Act
        var result = saturday.IsWeekday();

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void IsHoliday_DateInHolidaySet_ReturnsTrue()
    {
        // Arrange
        var holiday = new DateTime(2023, 1, 2);
        var holidays = new HashSet<DateTime> { holiday };

        // Act
        var result = holiday.IsHoliday(holidays);

        // Assert
        Assert.True(result);
    }

    [Fact]
    public void IsHoliday_HolidayAtDifferentTimeOfDay_ReturnsTrue()
    {
        // Arrange
        var date = new DateTime(2026, 12, 25, 15, 0, 0);
        var holidays = new HashSet<DateTime> { new(2026, 12, 25) }; // Friday

        // Act
        var result = date.IsHoliday(holidays);

        // Assert
        Assert.True(result);
    }

    [Fact]
    public void NextWorkingDay_HolidayAtDifferentTimeOfDay_SkipsHoliday()
    {
        // Arrange
        var date = new DateTime(2026, 12, 24, 15, 0, 0);
        var holidays = new HashSet<DateTime> { new(2026, 12, 25) }; // Friday

        // Act
        var result = date.NextWorkingDay(holidays);

        // Assert
        Assert.Equal(new(2026, 12, 28, 15, 0, 0), result);
    }

    [Fact]
    public void AddWorkingDays_HolidayAtDifferentTimeOfDay_SkipsHoliday()
    {
        // Arrange
        var date = new DateTime(2026, 12, 24, 15, 0, 0);
        var holidays = new HashSet<DateTime> { new(2026, 12, 25) }; // Friday

        // Act
        var result = date.AddWorkingDays(1, holidays);

        // Assert
        Assert.Equal(new(2026, 12, 28, 15, 0, 0), result);
    }

    [Fact]
    public void RemoveWorkingDays_HolidayAtDifferentTimeOfDay_SkipsHoliday()
    {
        // Arrange
        var date = new DateTime(2026, 12, 28, 15, 0, 0);
        var holidays = new HashSet<DateTime> { new(2026, 12, 25) }; // Friday

        // Act
        var result = date.RemoveWorkingDays(1, holidays);

        // Assert
        Assert.Equal(new(2026, 12, 24, 15, 0, 0), result);
    }

    [Fact]
    public void IsHoliday_DateNotInHolidaySet_ReturnsFalse()
    {
        // Arrange
        var date = new DateTime(2023, 1, 3);
        var holidays = new HashSet<DateTime> { new(2023, 1, 2) };

        // Act
        var result = date.IsHoliday(holidays);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void IsHoliday_HolidaysNull_ReturnsFalse()
    {
        // Arrange
        var date = new DateTime(2023, 1, 2);

        // Act
        var result = date.IsHoliday();

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void IsWorkingDay_WeekdayNotHoliday_ReturnsTrue()
    {
        // Arrange
        var date = new DateTime(2023, 1, 3); // Tuesday
        var holidays = new HashSet<DateTime> { new(2023, 1, 2) };

        // Act
        var result = date.IsWorkingDay(holidays);

        // Assert
        Assert.True(result);
    }

    [Fact]
    public void IsWorkingDay_Weekend_ReturnsFalse()
    {
        // Arrange
        var date = new DateTime(2023, 1, 7); // Saturday
        var holidays = new HashSet<DateTime> { new(2023, 1, 2) };

        // Act
        var result = date.IsWorkingDay(holidays);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void IsWorkingDay_WeekdayHoliday_ReturnsFalse()
    {
        // Arrange
        var date = new DateTime(2023, 1, 3); // Tuesday
        var holidays = new HashSet<DateTime> { date };

        // Act
        var result = date.IsWorkingDay(holidays);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void NextWorkingDay_FromWeekday_ReturnsNextDay()
    {
        // Arrange
        var tuesday = new DateTime(2023, 1, 3);

        // Act
        var result = tuesday.NextWorkingDay();

        // Assert
        Assert.Equal(new(2023, 1, 4), result); // Wednesday
    }

    [Fact]
    public void NextWorkingDay_FromFriday_ReturnsMonday()
    {
        // Arrange
        var friday = new DateTime(2023, 1, 6);

        // Act
        var result = friday.NextWorkingDay();

        // Assert
        Assert.Equal(new(2023, 1, 9), result); // Monday
    }

    [Fact]
    public void NextWorkingDay_FromSaturday_ReturnsMonday()
    {
        // Arrange
        var saturday = new DateTime(2023, 1, 7);

        // Act
        var result = saturday.NextWorkingDay();

        // Assert
        Assert.Equal(new(2023, 1, 9), result); // Monday
    }

    [Fact]
    public void NextWorkingDay_FromSunday_ReturnsMonday()
    {
        // Arrange
        var sunday = new DateTime(2023, 1, 8);

        // Act
        var result = sunday.NextWorkingDay();

        // Assert
        Assert.Equal(new(2023, 1, 9), result); // Monday
    }

    [Fact]
    public void NextWorkingDay_WeekdayWithHoliday_SkipsHoliday()
    {
        // Arrange
        var tuesday = new DateTime(2023, 1, 3);
        var holidays = new HashSet<DateTime> { new(2023, 1, 4) }; // Wednesday is a holiday

        // Act
        var result = tuesday.NextWorkingDay(holidays);

        // Assert
        Assert.Equal(new(2023, 1, 5), result); // Thursday
    }

    [Fact]
    public void NextWorkingDay_MultipleConsecutiveHolidays_SkipsAll()
    {
        // Arrange
        var monday = new DateTime(2023, 1, 2);
        var holidays = new HashSet<DateTime>
        {
            new(2023, 1, 3), // Tuesday
            new(2023, 1, 4), // Wednesday
            new(2023, 1, 5), // Thursday
        };

        // Act
        var result = monday.NextWorkingDay(holidays);

        // Assert
        Assert.Equal(new(2023, 1, 6), result); // Friday
    }

    [Fact]
    public void AddWorkingDays_ZeroDays_ReturnsSameDate()
    {
        // Arrange
        var date = new DateTime(2023, 1, 3); // Tuesday

        // Act
        var result = date.AddWorkingDays(0);

        // Assert
        Assert.Equal(date, result);
    }

    [Fact]
    public void AddWorkingDays_OneDayFromWeekday_ReturnsNextWeekday()
    {
        // Arrange
        var tuesday = new DateTime(2023, 1, 3);

        // Act
        var result = tuesday.AddWorkingDays(1);

        // Assert
        Assert.Equal(new(2023, 1, 4), result); // Wednesday
    }

    [Fact]
    public void AddWorkingDays_OneWeek_ReturnsCorrectDate()
    {
        // Arrange
        var monday = new DateTime(2023, 1, 2);

        // Act
        var result = monday.AddWorkingDays(5); // One work week

        // Assert
        Assert.Equal(new(2023, 1, 9), result); // Next Monday
    }

    [Fact]
    public void AddWorkingDays_SpanningWeekend_SkipsWeekend()
    {
        // Arrange
        var friday = new DateTime(2023, 1, 6);

        // Act
        var result = friday.AddWorkingDays(1);

        // Assert
        Assert.Equal(new(2023, 1, 9), result); // Monday
    }

    [Fact]
    public void AddWorkingDays_WithHolidays_SkipsHolidays()
    {
        // Arrange
        var monday = new DateTime(2023, 1, 2);
        var holidays = new HashSet<DateTime>
        {
            new(2023, 1, 3), // Tuesday is a holiday
            new(2023, 1, 6), // Friday is a holiday
        };

        // Act
        var result = monday.AddWorkingDays(3, holidays);

        // Assert
        Assert.Equal(new(2023, 1, 9), result); // Monday
    }

    [Fact]
    public void RemoveWorkingDays_ZeroDays_ReturnsSameDate()
    {
        // Arrange
        var date = new DateTime(2023, 1, 3); // Tuesday

        // Act
        var result = date.RemoveWorkingDays(0);

        // Assert
        Assert.Equal(date, result);
    }

    [Fact]
    public void RemoveWorkingDays_OneDayFromWeekday_ReturnsPreviousWeekday()
    {
        // Arrange
        var tuesday = new DateTime(2023, 1, 3);

        // Act
        var result = tuesday.RemoveWorkingDays(1);

        // Assert
        Assert.Equal(new(2023, 1, 2), result); // Monday
    }

    [Fact]
    public void RemoveWorkingDays_OneWeek_ReturnsCorrectDate()
    {
        // Arrange
        var monday = new DateTime(2023, 1, 9);

        // Act
        var result = monday.RemoveWorkingDays(5); // One work week

        // Assert
        Assert.Equal(new(2023, 1, 2), result); // Previous Monday
    }

    [Fact]
    public void RemoveWorkingDays_SpanningWeekend_SkipsWeekend()
    {
        // Arrange
        var monday = new DateTime(2023, 1, 9);

        // Act
        var result = monday.RemoveWorkingDays(1);

        // Assert
        Assert.Equal(new(2023, 1, 6), result); // Friday
    }

    [Fact]
    public void RemoveWorkingDays_WithHolidays_SkipsHolidays()
    {
        // Arrange
        var wednesday = new DateTime(2023, 1, 11);
        var holidays = new HashSet<DateTime>
        {
            new(2023, 1, 9), // Monday is a holiday
            new(2023, 1, 6), // Friday is a holiday
        };

        // Act
        var result = wednesday.RemoveWorkingDays(3, holidays);

        // Assert
        Assert.Equal(new(2023, 1, 4), result); // Wednesday
    }
}
