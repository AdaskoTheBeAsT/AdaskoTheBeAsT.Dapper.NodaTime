# Changelog

## Unreleased

### Added

- Added the `AdaskoTheBeAsT.Dapper.NodaTime.MySqlConnector` package and a dedicated MySQL integration suite for that client.
- Added `net11.0` targets for the core and all provider packages.

### Changed

- **Breaking:** `AdaskoTheBeAsT.Dapper.NodaTime.MySql` now uses `MySql.Data`. To keep using `MySqlConnector`, switch packages and registration classes as described in the [migration guide](MIGRATION.md#choose-the-package-for-your-mysql-client).
- **Breaking:** Removed the `net8.0`, `net9.0`, `net462`, `net47` and `net471` targets. Core retains `netstandard2.0` and `netstandard2.1`. `DateOnly` and `TimeOnly` parsing is available in the `net10.0` and `net11.0` assets.
- Raised the minimum Dapper and NodaTime versions to 2.1.100 and 3.3.7, respectively, and updated the database client dependencies.
- Switched tests to xUnit v3 across all test targets and configured `dotnet test` to use Microsoft.Testing.Platform.
- Updated CI to the v2 reusable workflow and moved NuGet publishing to a separate trusted-publishing job for lightweight release tags.

## [6.0.0](https://github.com/AdaskoTheBeAsT/AdaskoTheBeAsT.Dapper.NodaTime/releases/tag/v6.0.0)

- Split the library into a provider-neutral core and separate provider packages. Handler registration now requires an explicit provider configuration.
- Added default registration for `Period` and native parameter mappings for each provider. PostgreSQL and MySQL normalize `OffsetDateTime` to UTC.
- See the [5.x migration steps](MIGRATION.md#upgrading-from-5x-to-60) for the full list of breaking changes.
