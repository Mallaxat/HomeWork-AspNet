# AGENTS.md

- Single-project ASP.NET Core lesson sandbox: `asp-lesson-introduction`, `net11.0`, nullable + implicit usings enabled. No tests, CI, lint/format config, or NuGet packages; verification is a build plus a manual run.
- `Program.cs` is intentionally bare (`CreateBuilder` → `Build()` → `Run()`): no services, middleware, or mapped endpoints. A 404 on every route is expected; don't add controllers/scaffolding unless asked.
- Dev profile is `http`: `http://localhost:5080`, `ASPNETCORE_ENVIRONMENT=Development` (`launchSettings.json`, Rider run config `asp-lesson-introduction: http`). `asp-lesson-introduction.http` already targets port 5080.
- `dotnet` is not on PATH in this workspace shell; use the existing Rider run config or a located .NET 11 SDK instead of assuming `dotnet build` works.
- C# namespaces should use `asp_lesson_introduction` (`RootNamespace`), not the hyphenated project/folder name.
- `asp-lesson-introduction.csproj` contains a stale `_ContentIncludedByDefault Remove="Pages\Hello.cshtml"` entry and there is no `Pages` directory; ignore it unless doing Razor Pages work.
