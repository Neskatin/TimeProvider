# SecureHive.TimeProvider

[![PR Validation](https://github.com/Neskatin/TimeProvider/actions/workflows/pr.yml/badge.svg)](https://github.com/Neskatin/TimeProvider/actions/workflows/pr.yml)
[![Nightly](https://github.com/Neskatin/TimeProvider/actions/workflows/nightly.yml/badge.svg)](https://github.com/Neskatin/TimeProvider/actions/workflows/nightly.yml)
[![Deployment](https://github.com/Neskatin/TimeProvider/actions/workflows/deployment.yml/badge.svg)](https://github.com/Neskatin/TimeProvider/actions/workflows/deployment.yml)
[![License: MIT](https://img.shields.io/badge/License-MIT-blue.svg)](LICENSE)

Time zone-aware TimeProvider and date and time extensions for .NET.

This repository produces two packages:

- `SecureHive.TimeProvider`: concrete `ProjectTimeProvider` implementation and dependency injection registration helpers.
- `SecureHive.TimeProvider.Abstractions`: shared time zone configuration and extension methods for `TimeProvider`, `DateOnly`, `DateTime`, and `DateTimeOffset`.

## Features

- Register a `System.TimeProvider` that uses a configured project time zone.
- Use `Europe/Zurich` as the default project time zone.
- Configure the project time zone by IANA or Windows time zone ID using the built-in .NET `TimeZoneInfo` API.
- Convert `DateTime` and `DateTimeOffset` values to `DateOnly` or `TimeOnly`.
- Convert `DateTimeOffset` values into the configured project time zone.
- Work with weekdays, weekends, holidays, and working-day arithmetic for `DateOnly`, `DateTime`, and `DateTimeOffset`.

## Installation

Both packages target .NET 11.

Install the implementation package when you want dependency injection registration and `ProjectTimeProvider`:

```bash
dotnet add package SecureHive.TimeProvider
```

Install only the abstractions package when you only need the shared configuration and extension methods:

```bash
dotnet add package SecureHive.TimeProvider.Abstractions
```

## Usage

### Register a Project TimeProvider

```csharp
using Microsoft.Extensions.DependencyInjection;
using SecureHive.TimeProvider;

var services = new ServiceCollection();

// Uses the default project time zone: Europe/Zurich
services.AddProjectTimeProvider();

// Uses a custom time zone ID
services.AddProjectTimeProvider("America/New_York");

// Uses a TimeZoneInfo instance
services.AddProjectTimeProvider(TimeZoneInfo.Utc);
```

Use the `TryAddProjectTimeProvider` overloads when your application should keep an existing `System.TimeProvider` registration:

```csharp
services.TryAddProjectTimeProvider("UTC");
```

### Inject and Use TimeProvider

```csharp
using SecureHive.TimeProvider.Abstractions;

public sealed class BillingService(TimeProvider timeProvider)
{
    public DateOnly GetBillingDate()
    {
        return timeProvider.GetLocalDate();
    }

    public TimeOnly GetBillingTime()
    {
        return timeProvider.GetLocalTime();
    }
}
```

### Use the Static Project Provider

```csharp
using SecureHive.TimeProvider;

TimeProvider provider = ProjectTimeProvider.Project;
DateTimeOffset now = provider.GetLocalNow();
```

### Configure the Project Time Zone

```csharp
using SecureHive.TimeProvider.Abstractions;

ProjectTimeZone.SetTimeZone("UTC");
ProjectTimeZone.SetTimeZone(TimeZoneInfo.FindSystemTimeZoneById("Europe/London"));

string configuredId = ProjectTimeZone.TimeZone;
TimeZoneInfo configuredZone = ProjectTimeZone.TimeZoneInfo;
```

`ProjectTimeZone.SetTimeZone(string)` accepts either IANA or Windows time zone IDs via `TimeZoneInfo.FindSystemTimeZoneById`. Converting between IANA and Windows IDs requires ICU (not available in invariant globalization mode). Invalid time zone IDs throw `ArgumentException`.

### Convert Date and Time Values

```csharp
using SecureHive.TimeProvider.Abstractions;

DateTime dateTime = DateTime.Now;
DateOnly date = dateTime.ToDateOnly();
TimeOnly time = dateTime.ToTimeOnly();

DateTimeOffset dateTimeOffset = DateTimeOffset.UtcNow;
DateOnly offsetDate = dateTimeOffset.ToDateOnly();
TimeOnly offsetTime = dateTimeOffset.ToTimeOnly();

DateTimeOffset projectDateTime = dateTimeOffset.ToProjectTimeZone();
DateOnly projectDate = dateTimeOffset.ToProjectDate();
TimeOnly projectTime = dateTimeOffset.ToProjectTime();
```

### Work with Business Days

```csharp
using SecureHive.TimeProvider.Abstractions;

var date = new DateOnly(2026, 5, 8);
var holidays = new HashSet<DateOnly>
{
    new(2026, 5, 14),
};

bool isWeekend = date.IsWeekend();
bool isWeekday = date.IsWeekday();
bool isHoliday = date.IsHoliday(holidays);
bool isWorkingDay = date.IsWorkingDay(holidays);

DateOnly nextWorkingDay = date.NextWorkingDay(holidays);
DateOnly afterFiveWorkingDays = date.AddWorkingDays(5, holidays);
DateOnly beforeTwoWorkingDays = date.RemoveWorkingDays(2, holidays);
```

The same working-day helpers are available for `DateTime` and `DateTimeOffset`.

## Changelog

See [CHANGELOG.md](CHANGELOG.md) for version history.
