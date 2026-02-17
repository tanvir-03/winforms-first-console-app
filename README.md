# WinFormsFirstApp

Simple WinForms sample application targeting .NET 8 that demonstrates basic CRUD forms for `Customer` and `Product` models and uses a small JSON file data store.

Project layout

- `WinFormsFirstApp/` — WinForms application (forms, models, services).
- `WinFormsFirstApp.Tests/` — unit tests for validation logic (now using xUnit).

Getting started

1. Open the solution in Visual Studio 2022/2026 or run `dotnet` commands (requires .NET 8 SDK).
2. Restore NuGet packages and build:

   `dotnet restore`
   `dotnet build`

Running the app

- From Visual Studio: set `WinFormsFirstApp` as the startup project and run.
- From command line:

  `dotnet run --project WinFormsFirstApp`

Data storage

The app stores data as JSON files in a `data` directory located next to the app base directory. Paths are defined in `WinFormsFirstApp/Services/DataPaths.cs`:

- `customers.json` — customers list
- `products.json` — products list

If the `data` folder or files do not exist, the app will create them on first run.

Tests

- Tests are in `WinFormsFirstApp.Tests`. They use `xUnit` and include validation tests for `Customer` and `Product` validators.
- Ensure the following packages are referenced in the test project:

  - `xunit`
  - `xunit.runner.visualstudio`

Run tests:

`dotnet test`

Notes

- Tests were migrated from MSTest to xUnit (see `ValidationTests.cs`).
- Target framework: `.NET 8`.

License and contribution

This repository is a small sample — feel free to open issues or pull requests with improvements.
