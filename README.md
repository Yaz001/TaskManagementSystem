# Task Management System

An ASP.NET Core task API, a responsive browser workspace and a Windows Forms companion.

![Taskspace — sample workspace](docs/screenshots/workspace-cover.png)

[Mobile preview](docs/screenshots/workspace-mobile.png)

## Experience

- Create, edit, complete and remove tasks with due dates and descriptions.
- Search, completion filters and derived progress summaries.
- Account login/registration connected to the API; task records stay scoped to their owner on the server.
- Explicit sample workspace with browser-local persistence, separate from account records.
- Keyboard-operable controls, dialogs, mobile navigation and error feedback.
- Shared desktop styling for login, registration and the task grid.

## Stack and source

C# · ASP.NET Core 8 · EF Core · SQL Server · Windows Forms (.NET Framework 4.8) · JavaScript

| Path | Purpose |
| --- | --- |
| `src/api/` | API, migrations and browser frontend |
| `src/desktop/` | Windows client and shared `ModernTheme` |
| `src/TaskManagementSystem.sln` | Backend solution |
| `src/TaskManagementSystemApp.sln` | Desktop solution |

## Run

Configure `ConnectionStrings__DefaultConnection` and a private `Jwt__Key` locally. Keep issuer/audience settings consistent.

```sh
dotnet restore src/api/TaskManagementSystem.csproj
dotnet tool install --global dotnet-ef --version 8.0.8
dotnet ef database update --project src/api/TaskManagementSystem.csproj
dotnet run --project src/api/TaskManagementSystem.csproj
```

The browser frontend is served at `/`. Open `/?demo=1` for a local sample instead of an account. To preview it without the API, serve `src/api/wwwroot/` with a static HTTP server and open `index.html?demo=1`.

On Windows, open the desktop solution with .NET Framework 4.8 tooling, restore packages and match the forms' API addresses to your local service.

## Verification

The API builds. A portable .NET Framework 4.8 source-compilation check also passes via `dotnet build tests/DesktopCompile/DesktopCompile.csproj`; this is not Windows runtime execution. Browser checks cover sample-task creation, editing, completion, removal, persistence, filters and responsive layouts.

[Browser tests](tests/README.md)
