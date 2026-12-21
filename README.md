# VaaniDesk — Server

Backend API for **VaaniDesk**, a voice AI agent platform. Businesses will be able to create AI voice agents that answer calls, hold natural conversations, and take actions such as booking appointments.

> **Status:** early development — Milestone 0 (project setup) in progress.

## Tech stack

- **C# / ASP.NET Core** (.NET 10), controller-based Web API
- **OpenAPI** document generation + **Swagger UI** (NSwag) for exploring the API

Frontend lives in a separate repo: `vaanidesk-web` (coming soon).

## Getting started

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)

### Run locally

```bash
git clone https://github.com/cSahu14/vaanidesk-server.git
cd vaanidesk-server
dotnet run
```

The API starts at **http://localhost:5222**.

| What | URL |
|---|---|
| Health check | http://localhost:5222/api/v1/health |
| Swagger UI (Development only) | http://localhost:5222/swagger |
| OpenAPI document | http://localhost:5222/openapi/v1.json |

You can also send requests from `vani-desk.http` in VS Code or Visual Studio.

## API

All endpoints are versioned under `/api/v1`.

### `GET /api/v1/health`

Returns the service status and version.

```json
{
  "status": "Healthy",
  "app": "VaaniDesk",
  "version": "0.1.0",
  "timestamp": "2026-12-13T00:00:00Z"
}
```

## Configuration

Settings live in `appsettings.json` (and `appsettings.Development.json` for local overrides).

| Key | Description | Example |
|---|---|---|
| `App:Name` | Application name shown in the health response | `VaaniDesk` |
| `App:Version` | Current version shown in the health response | `0.1.0` |

Secrets (API keys, connection strings) must **never** be committed. Use [user secrets](https://learn.microsoft.com/aspnet/core/security/app-secrets) locally and environment variables in deployment.

"Set your LLM API key (run in the project folder):

``` 
dotnet user-secrets set "Llm:ApiKey" "<your key>" 
```

## Project structure

```
Controllers/   API controllers
Models/        Request/response DTOs
Options/       Strongly typed configuration classes
Routes/        Shared route constants (API prefix)
Program.cs     App startup: services and middleware
```

## Roadmap

- [done ] **Milestone 0** — Project setup: health endpoint, configuration, request logging, error handling
- [ ] **Milestone 1** — Agents: create and configure voice agents (stored in a database)
- [ ] **Milestone 2** — AI providers: speech-to-text, LLM, and text-to-speech behind interfaces
- [ ] **Milestone 3** — Call sessions and call lifecycle
- [ ] **Milestone 4** — Text-based conversation simulation
- [ ] **Milestone 5** — Real-time voice over WebSockets
- [ ] **Milestone 6** — Agent tools (e.g., appointment booking)
