# Project Context

- **Owner:** Diego Orozco
- **Project:** BackendTest — Senior Backend Developer Test: .NET 8 order management microservices platform (Product Service + Order Service)
- **Stack:** .NET 8, ASP.NET Core Web API, EF Core, MediatR/CQRS, FluentValidation, Polly, xUnit/Moq/FluentAssertions, Docker, docker-compose, SQL Server/PostgreSQL
- **Created:** 2026-08-26

## Learnings

<!-- Append new learnings below. Each entry is something lasting about the project. -->

- 2026-08-26: Docker topology is fixed around host ports 5001/5002, service-name DNS on `ordermanagement-network`, and `ProductService__BaseUrl=http://productservice:8080`. Health probes were intentionally omitted because no `/health` endpoint or ASP.NET Core health-check registration exists yet.
