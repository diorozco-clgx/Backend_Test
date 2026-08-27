# Project Context

- **Owner:** Diego Orozco
- **Project:** BackendTest — Senior Backend Developer Test: .NET 8 order management microservices platform (Product Service + Order Service)
- **Stack:** .NET 8, ASP.NET Core Web API, EF Core, MediatR/CQRS, FluentValidation, Polly, xUnit/Moq/FluentAssertions, Docker, docker-compose, SQL Server/PostgreSQL
- **Created:** 2026-08-26

## Learnings

<!-- Append new learnings below. Each entry is something lasting about the project. -->

- 2026-08-26: Repository-wide architecture is now confirmed as four-layer `ServiceName.Layer` projects with SQL Server + EF Core and a shared JSON error envelope. The decisions inbox was merged into `.squad\decisions.md`, and Scribe verified the source inbox files remain in place for traceability.
