# Squad Decisions

## Active Decisions

- **Solution structure:** Both microservices use explicit Clean Architecture layering with separate `Domain`, `Application`, `Infrastructure`, and `Api` projects, following the `ServiceName.Layer` naming convention.
- **Persistence standard:** SQL Server is the database provider for both ProductService and OrderService, with EF Core handling persistence, migrations, and seeded starter data.
- **Shared error contract:** Both APIs standardize exception responses around a JSON envelope containing `correlationId`, `statusCode`, `message`, `timestampUtc`, and optional validation `errors`.
- **Product API contract:** `GET /api/products` accepts `page` and `pageSize` and returns `{ totalCount, items }`; `PUT /api/products/{id}` returns the updated product payload.
- **Validation approach:** FluentValidation is applied in the application layer so business validation stays outside controllers and surfaces through the shared API error handling strategy.
- **Order-to-product integration:** OrderService uses a typed `HttpClient` to call `GET /api/products/{id}` and expects either `200 OK` with `Id`, `Name`, `Price`, and `Stock`, or `404 Not Found`; JSON property matching is case-insensitive.
- **Resilience policy:** ProductService HTTP calls from OrderService use Polly transient retries with 3 attempts and exponential backoff of `2^n` seconds.
- **CQRS tradeoff:** The current design intentionally keeps a focused `OrderAppService` instead of adding MediatR/CQRS to reduce ceremony and package/configuration churn for the required scope.
- **Docker topology:** Docker Compose runs SQL Server plus both APIs on the `ordermanagement-network` bridge network, mapping host ports `5001` and `5002` to container port `8080`; inter-container calls use service-name DNS and `ProductService__BaseUrl=http://productservice:8080`.
- **Secrets handling:** Docker secrets are represented with placeholders and `.env` override support; `.env.example` is provided and real credentials should not be committed.
- **Known platform gap:** Health-check endpoints and ASP.NET Core health-check registration are not implemented yet, so Docker health probes were intentionally not added.
- **Testing direction:** The test plan assumes xUnit, Moq, FluentAssertions, EF Core InMemory, and coverlet, with a target of at least 80% coverage and conventional API expectations such as `400` for validation failures and `404` for missing owned resources.

## Governance

- All meaningful changes require team consensus
- Document architectural decisions here
- Keep history focused on work, decisions focused on direction
