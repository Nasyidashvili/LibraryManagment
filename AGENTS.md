# Repository Guidelines

## Project Structure

This is a .NET 11 solution organized as three projects: `libraryAPI/` contains the librarian ASP.NET Core API, `Library.Member/` contains the member API, and `Library.Shared/` holds code shared by both services. Each API has its own `Program.cs`, configuration files, launch settings, and `.http` request examples. No test project or dedicated assets directory is present yet.

## Build, Test, and Development Commands

Run commands from the repository root:

- `dotnet restore libraryAPI.slnx` restores solution dependencies.
- `dotnet build libraryAPI/Library.Librarian.csproj` builds the librarian API.
- `dotnet build Library.Member/Library.Member.csproj` builds the member API.
- `dotnet run --project Library.Member/Library.Member.csproj` starts the member API locally; use `dotnet run --project libraryAPI/Library.Librarian.csproj` for the librarian API.

The solution file currently references `libraryAPI/libraryAPI.csproj`, which is absent from the checked-in workspace. Until that reference is corrected, build projects directly as shown above. No automated test project is currently available; run `dotnet test <path-to-test-project>` after adding or locating one.

## Coding Style & Naming

Use the existing C# conventions: four-space indentation, nullable reference types, and implicit usings. Name types and public members in `PascalCase`, locals and parameters in `camelCase`, and interfaces with an `I` prefix. Keep API-specific code in its service project and shared types or utilities in `Library.Shared`. Follow the SDK formatter with `dotnet format <project.csproj>` when making broad style changes.

## Testing Guidelines

There is no test project in this workspace. Add tests in a dedicated project (for example, `Library.Member.Tests`) using the repository's target framework and reference the API or shared project under test. Name test files and methods for the behavior they cover, and run the test project with `dotnet test <project.csproj>`.

## Commits and Pull Requests

Git metadata is not available in this workspace, so no established commit subject convention could be confirmed. Use a short imperative subject that describes one change. A pull request should explain the behavior change, list validation commands and results, link any related issue, and include request/response examples or screenshots when an API change affects consumers.

## Configuration and Security

Keep environment-specific values in `appsettings.Development.json` or local environment variables. Do not commit credentials, tokens, or production secrets. Update the relevant `.http` examples when changing an endpoint so contributors can exercise it locally.
