🇪🇸 [Versión en español](README.es.md)

# Order Management Microservices

This repository contains a .NET 8 `OrderManagement.sln` with two microservices:

- **ProductService**: product catalog CRUD + paginated listing
- **OrderService**: order creation, listing, lookup, and status updates

Each service follows the same Clean Architecture split:

- `*.Domain`
- `*.Application`
- `*.Infrastructure`
- `*.Api`

Both services use EF Core with SQL Server, run migrations on startup, and seed sample data.

## Prerequisites

- .NET 8 SDK
- SQL Server LocalDB for local development, or another SQL Server instance if you override the connection strings
- Docker Desktop (for containerized execution)

## Run locally

The solution builds from the repo root:

```powershell
dotnet restore .\OrderManagement.sln
dotnet build .\OrderManagement.sln
```

### 1) Start ProductService

`ProductService.Api` defaults to LocalDB in development and exposes an HTTP launch profile on port `5242`.

```powershell
dotnet run --project .\src\ProductService\ProductService.Api\ProductService.Api.csproj --launch-profile http
```

### 2) Start OrderService

`OrderService` must know where `ProductService` is running. The checked-in development URL should be overridden locally so it matches the actual ProductService launch profile.

```powershell
$env:ProductService__BaseUrl = "http://localhost:5242/"
dotnet run --project .\src\OrderService\OrderService.Api\OrderService.Api.csproj --launch-profile http
```

`OrderService.Api` uses LocalDB in development and exposes an HTTP launch profile on port `5075`.

### Optional local overrides

If you are not using LocalDB, override the connection strings before running either API:

```powershell
$env:ConnectionStrings__ProductDatabase = "Server=YOUR_SQL_SERVER;Database=ProductServiceDb;Trusted_Connection=True;TrustServerCertificate=True;"
$env:ConnectionStrings__OrderDatabase = "Server=YOUR_SQL_SERVER;Database=OrderServiceDb;Trusted_Connection=True;TrustServerCertificate=True;"
```

## Run with Docker Compose

1. Copy `.env.example` to `.env`
2. Replace `SA_PASSWORD` with a strong value for your machine/environment
3. Run:

```powershell
docker compose up --build
```

Container endpoints:

- **ProductService**: `http://localhost:5001`
- **OrderService**: `http://localhost:5002`
- **SQL Server**: `localhost:1433`

> The SQL Server SA password must be overridden through `.env`; do not keep the example password for real usage.

## System architecture

### Service boundaries

- **ProductService** owns product data: name, description, price, stock, and product lifecycle operations.
- **OrderService** owns order data: customer id, status, order date, total amount, and line items.

That split keeps catalog concerns separate from order workflow concerns, while still allowing `OrderService` to validate product existence and stock through an HTTP integration.

### Clean Architecture per service

- **Domain**: entities such as `Product`, `Order`, `OrderItem`, and `OrderStatus`
- **Application**: use-case orchestration, DTOs/contracts, validators, and service interfaces
- **Infrastructure**: EF Core persistence, repository implementations, DbContexts, seed data, and the ProductService HTTP client used by `OrderService`
- **API**: controllers, startup wiring, Serilog configuration, and centralized exception middleware

### Persistence and integration

- Both services use **EF Core + SQL Server**
- Both APIs call `Database.Migrate()` on startup
- Both DbContexts seed starter records
- `OrderService` calls `ProductService` via a typed `HttpClient`
- Polly adds transient HTTP retries with exponential backoff

### Cross-cutting concerns

- Centralized exception middleware returns a shared JSON error envelope with correlation id, status code, message, timestamp, and optional validation errors
- Serilog is configured in both APIs for console/file logging

## Technical decisions captured in the repo

- **Pagination contract**: `GET /api/products?page={n}&pageSize={n}` returns `{ totalCount, items }`
- **Retry policy**: `OrderService` retries transient ProductService HTTP failures 3 times with exponential backoff (`2^n` seconds)
- **CQRS tradeoff**: the solution intentionally uses focused application services instead of MediatR/CQRS to keep the implementation lean
- **Docker networking**: containers communicate by service name on `ordermanagement-network`; `orderservice` reaches `productservice` at `http://productservice:8080`
- **Health-check gap**: compose-level health checks were deferred because no `/health` endpoint or ASP.NET Core health-check registration exists yet

## Known gaps / bonus items not done

- **No MediatR/CQRS pipeline**: the application layer uses direct app services instead of commands/queries/handlers
- **No health-check endpoints yet**: neither API exposes `/health`, and compose does not currently perform service health probing
- **No CI/CD pipeline**: there is no build/test/deploy automation in the repository yet
- **No real service discovery or gateway layer**: local and container execution rely on fixed base URLs and Docker DNS rather than a registry or gateway
