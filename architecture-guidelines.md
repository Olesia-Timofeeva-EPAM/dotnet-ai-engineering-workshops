# Sample Architecture Guidelines

These guidelines describe the conventions used by this workshop sample. They are deliberately lightweight and are not a mandate for every production system.

## Application style
- ASP.NET Core Web API using controllers.
- Keep HTTP concerns in controllers; delegate business rules to application services.
- Keep domain models independent of HTTP request/response DTOs.
- Register application services and repositories through dependency injection.

## Naming and code
- Use descriptive names and async suffixes for asynchronous methods.
- Prefer constructor injection.
- Validate external input at the API boundary.
- Return appropriate HTTP status codes.
- Do not expose internal exception details to API clients.

## Data and persistence
- `IOrderRepository` is the persistence boundary.
- The sample uses an in-memory implementation for workshop simplicity.
- A production implementation would need durable storage, concurrency handling, migrations, and operational monitoring.

## Cross-cutting concerns
- Health endpoint: `/health`.
- Production systems should add structured logging, tracing, metrics, authentication, authorization, rate limiting, and centralized exception handling as required by their threat model.
- Never log credentials, payment details, or unnecessary personal data.

## Agent instructions
When analyzing this repository:
1. Distinguish observed implementation from recommendations.
2. Cite file paths and symbols for important claims.
3. Do not claim that a database, message broker, authentication provider, or email provider exists unless source code proves it.
4. List unknowns explicitly.
5. Do not invent endpoints or DTO fields.
