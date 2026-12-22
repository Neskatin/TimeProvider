# Change Log - TimeProvider

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](http://keepachangelog.com/)
and this project adheres to [Semantic Versioning](http://semver.org/).

## [Unreleased]

### Added

- Migrated the `SecureHive.TimeProvider` and `SecureHive.TimeProvider.Abstractions` packages from Azure DevOps.

### Removed

- Removed the `TimeZoneConverter` dependency in favor of the built-in `TimeZoneInfo.FindSystemTimeZoneById` API.
