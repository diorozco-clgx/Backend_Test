# Project Context

- **Owner:** Diego Orozco
- **Project:** BackendTest — Senior Backend Developer Test: .NET 8 order management microservices platform (Product Service + Order Service)
- **Stack:** .NET 8, ASP.NET Core Web API, EF Core, MediatR/CQRS, FluentValidation, Polly, xUnit/Moq/FluentAssertions, Docker, docker-compose, SQL Server/PostgreSQL
- **Created:** 2026-08-26

## Learnings

<!-- Append new learnings below. Each entry is something lasting about the project. -->

- 2026-08-26: ProductService now exposes contract shapes consumed across the team: `GET /api/products` returns `{ totalCount, items }`, and product lookups are consumed by OrderService as `Id`, `Name`, `Price`, and `Stock` with case-insensitive JSON handling.
