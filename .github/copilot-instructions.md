# CopilotDemo Project Guidelines

## Architecture

- `src/app/` — .NET 10 console application (`CopilotDemo.csproj`)
- `src/test/` — xUnit test project (`CopilotDemo.Tests.csproj`) with a project reference to `src/app/`
- `CopilotDemo.sln` — solution file at the repo root

## Build and Test

```bash
dotnet build          # build all projects
dotnet test           # run all xUnit tests
dotnet run --project src/app   # run the console app
```

## Conventions

- Target framework: **net10.0**
- Tests use **xUnit** (`[Fact]`, `[Theory]`); place test files in `src/test/`
- Keep `Program.cs` in `src/app/` as the entry point; extract logic to separate classes so it can be tested
- Use `internal` visibility on app classes; the test project accesses them via the project reference

## Code Style

- Follow standard C# naming conventions (PascalCase for types/members, camelCase for locals)
- Prefer top-level statements in `Program.cs`
- Do not suppress nullable warnings; keep `<Nullable>enable</Nullable>` on

