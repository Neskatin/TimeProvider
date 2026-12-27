# Change Log - TimeProvider

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](http://keepachangelog.com/)
and this project adheres to [Semantic Versioning](http://semver.org/).

## [Unreleased]

## [1.1.0] - 2026-12-27

### Added

- `SecureHive.TimeProvider` and `SecureHive.TimeProvider.Abstractions` are now marked as compatible with trimming and Native AOT.

## [1.0.0] - 2026-12-22

### Added

- First GitHub Packages release of `SecureHive.TimeProvider` and `SecureHive.TimeProvider.Abstractions`, migrated from Azure DevOps. Both packages target .NET 11.
- Configurable project time zone support for `TimeProvider`, dependency injection registration, and extensions for date and time conversion and working-day calculations.

### Fixed

- Holiday checks for `DateTime` and `DateTimeOffset` now compare calendar dates and ignore the time of day.

### Removed

- Removed the `TimeZoneConverter` dependency in favor of the built-in `TimeZoneInfo.FindSystemTimeZoneById` API.
