# Project Context

- **Owner:** Diego Orozco
- **Project:** BackendTest — Senior Backend Developer Test: .NET 8 order management microservices platform (Product Service + Order Service)
- **Stack:** .NET 8, ASP.NET Core Web API, EF Core, MediatR/CQRS, FluentValidation, Polly, xUnit/Moq/FluentAssertions, Docker, docker-compose, SQL Server/PostgreSQL
- **Created:** 2026-08-26

## Learnings

<!-- Append new learnings below. Each entry is something lasting about the project. -->

- 2026-08-26: OrderService currently depends on ProductService lookups returning either a product payload (`Id`, `Name`, `Price`, `Stock`) or `404`, with Polly retries set to 3 exponential-backoff attempts. The plain `OrderAppService` approach is an intentional tradeoff, not an unfinished CQRS migration.
