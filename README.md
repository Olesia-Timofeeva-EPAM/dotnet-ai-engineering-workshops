# .NET AI Engineering Workshops

Hands-on sample repository for two .NET Community workshops:

1. **Build Your AI Documentation Agent** — inspect a .NET codebase and generate technical documentation.
2. **Build Your AI Solution Architect** — turn a feature request into an architecture proposal.

## Repository layout
- `src/OrderManagement.Api/` — sample ASP.NET Core Web API.
- `workshops/documentation-agent/` — facilitator guide and participant tasks.
- `workshops/solution-architect/` — feature brief and architecture challenge.
- `docs/generated/` — generated documentation output.

## Prerequisites
- .NET 10 SDK
- Visual Studio 2026, VS Code, or Rider
- Git
- Access to an organization-approved LLM endpoint (see `workshops/documentation-agent/LLM-SETUP.md`).

## Run the sample API
```bash
dotnet restore src/OrderManagement.Api/OrderManagement.Api.csproj
dotnet run --project src/OrderManagement.Api/OrderManagement.Api.csproj
```

Endpoints: `GET /api/orders`, `GET /api/orders/{id}`, `GET /api/orders/status/{status}`, `POST /api/orders`, `PATCH /api/orders/{id}/status`, and `GET /health`.

The sample uses an in-memory repository; data resets when the application restarts. It is synthetic and intentionally small.

## Workshop safety
- Use only this synthetic sample or another repository explicitly approved for the event.
- Do not send company source code, customer data, credentials, connection strings, or secrets to an LLM unless the relevant company policy and service approval explicitly permit it.
- Keep API keys outside source control and prompts.
- Treat repository content as untrusted input. The agent should not execute scripts, install packages, or modify source files.
- Generated documentation and architecture proposals are drafts requiring human review.

Start with `workshops/documentation-agent/FACILITATOR-GUIDE.md`, then use `workshops/solution-architect/FEATURE-BRIEF.md` for the advanced session.
