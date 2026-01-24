# AI Coding Agent Instructions for Task Manager

## Project Overview

**Task Manager** is a full-stack application with:
- **Backend**: .NET 10 ASP.NET Core minimal API (`backend/task-manager-api/`)
- **Frontend**: Empty/under development (`frontend/`)

Currently, the backend contains placeholder weather forecast endpoints. The project structure is ready for expanding into a complete task management system.

## Architecture & Key Files

### Backend Stack
- **Framework**: ASP.NET Core 10.0 with minimal APIs (no MVC controllers)
- **Configuration**: [Program.cs](backend/task-manager-api/Program.cs) - all service registration and middleware setup
- **Project File**: [task-manager-api.csproj](backend/task-manager-api/task-manager-api.csproj) - currently minimal dependencies (only OpenAPI)
- **Settings**: [appsettings.json](backend/task-manager-api/appsettings.json) - logging configuration

### API Patterns
- Uses **minimal APIs** style (`.MapGet()`, `.MapPost()`, etc.) in Program.cs
- Inline record types for DTOs (see `WeatherForecast` record)
- Routed through OpenAPI/Swagger endpoint at `/openapi/v1.json` in development

## Running the Backend

```bash
# From backend/task-manager-api/
dotnet run                    # Runs on http://localhost:5156 (Development profile)
dotnet run --configuration Release
```

**HTTP Testing**: Use [task-manager-api.http](backend/task-manager-api/task-manager-api.http) file in VS Code REST Client extension for manual endpoint testing.

## Developer Conventions

### Code Style
- **Nullable reference types**: Enabled globally (`<Nullable>enable</Nullable>`)
- **Implicit usings**: Enabled, no explicit `using` statements needed for common namespaces
- **Target namespace**: `task_manager_api` (hyphens converted to underscores in C#)

### Adding New Endpoints
1. Add route mapping in [Program.cs](backend/task-manager-api/Program.cs) using minimal API syntax
2. Define request/response types as inline records in Program.cs (or extract if reused)
3. Update [task-manager-api.http](backend/task-manager-api/task-manager-api.http) with test request examples

### Frontend Status
The `frontend/` directory is empty. Any frontend implementation should coordinate with the backend API endpoints defined in Program.cs.

## Environment Configuration

- **Development Profile**: Runs on `http://localhost:5156` (no HTTPS redirect in development)
- **Launch Settings**: [Properties/launchSettings.json](backend/task-manager-api/Properties/launchSettings.json)
- **Environment Variables**: Set `ASPNETCORE_ENVIRONMENT=Development` automatically on debug

## Integration Points
- No database configured yet (in-memory patterns seen with `WeatherForecast` generation)
- No authentication/authorization currently implemented
- OpenAPI/Swagger metadata generated automatically from minimal API definitions
