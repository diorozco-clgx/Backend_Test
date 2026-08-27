🇺🇸 [English version](README.md)

# Microservicios de gestión de pedidos

Este repositorio contiene una solución `.NET 8` `OrderManagement.sln` con dos microservicios:

- **ProductService**: CRUD del catálogo de productos + listado paginado
- **OrderService**: creación de pedidos, listado, consulta y actualizaciones de estado

Cada servicio sigue la misma separación de Clean Architecture:

- `*.Domain`
- `*.Application`
- `*.Infrastructure`
- `*.Api`

Ambos servicios usan EF Core con SQL Server, ejecutan migraciones al iniciar y cargan datos de ejemplo.

## Requisitos previos

- .NET 8 SDK
- SQL Server LocalDB para desarrollo local, u otra instancia de SQL Server si reemplazas las cadenas de conexión
- Docker Desktop (para ejecución en contenedores)

## Ejecutar localmente

La solución compila desde la raíz del repositorio:

```powershell
dotnet restore .\OrderManagement.sln
dotnet build .\OrderManagement.sln
```

### 1) Iniciar ProductService

`ProductService.Api` usa LocalDB por defecto en desarrollo y expone un perfil de inicio HTTP en el puerto `5242`.

```powershell
dotnet run --project .\src\ProductService\ProductService.Api\ProductService.Api.csproj --launch-profile http
```

### 2) Iniciar OrderService

`OrderService` debe saber dónde se está ejecutando `ProductService`. La URL de desarrollo incluida en el repositorio debe reemplazarse localmente para que coincida con el perfil de inicio real de ProductService.

```powershell
$env:ProductService__BaseUrl = "http://localhost:5242/"
dotnet run --project .\src\OrderService\OrderService.Api\OrderService.Api.csproj --launch-profile http
```

`OrderService.Api` usa LocalDB en desarrollo y expone un perfil de inicio HTTP en el puerto `5075`.

### Reemplazos locales opcionales

Si no estás usando LocalDB, reemplaza las cadenas de conexión antes de ejecutar cualquiera de las APIs:

```powershell
$env:ConnectionStrings__ProductDatabase = "Server=YOUR_SQL_SERVER;Database=ProductServiceDb;Trusted_Connection=True;TrustServerCertificate=True;"
$env:ConnectionStrings__OrderDatabase = "Server=YOUR_SQL_SERVER;Database=OrderServiceDb;Trusted_Connection=True;TrustServerCertificate=True;"
```

## Ejecutar con Docker Compose

1. Copia `.env.example` a `.env`
2. Reemplaza `SA_PASSWORD` por un valor seguro para tu equipo/entorno
3. Ejecuta:

```powershell
docker compose up --build
```

Puntos de acceso de los contenedores:

- **ProductService**: `http://localhost:5001`
- **OrderService**: `http://localhost:5002`
- **SQL Server**: `localhost:1433`

> La contraseña SA de SQL Server debe reemplazarse mediante `.env`; no mantengas la contraseña de ejemplo en un uso real.

## Arquitectura del sistema

### Límites de servicio

- **ProductService** es dueño de los datos del producto: nombre, descripción, precio, stock y operaciones del ciclo de vida del producto.
- **OrderService** es dueño de los datos del pedido: id del cliente, estado, fecha del pedido, monto total y líneas del pedido.

Esa división mantiene separados los temas del catálogo y los del flujo de pedidos, al tiempo que permite que `OrderService` valide la existencia del producto y el stock mediante una integración HTTP.

### Clean Architecture por servicio

- **Domain**: entidades como `Product`, `Order`, `OrderItem` y `OrderStatus`
- **Application**: orquestación de casos de uso, DTOs/contratos, validadores e interfaces de servicios
- **Infrastructure**: persistencia con EF Core, implementaciones de repositorios, DbContexts, datos semilla y el cliente HTTP de ProductService usado por `OrderService`
- **API**: controladores, configuración de arranque, configuración de Serilog y middleware centralizado de excepciones

### Persistencia e integración

- Ambos servicios usan **EF Core + SQL Server**
- Ambas APIs llaman a `Database.Migrate()` al iniciar
- Ambos DbContexts cargan registros iniciales
- `OrderService` llama a `ProductService` mediante un `HttpClient` tipado
- Polly agrega reintentos HTTP transitorios con retroceso exponencial

### Aspectos transversales

- El middleware centralizado de excepciones devuelve un sobre JSON de error compartido con correlation id, status code, message, timestamp y errores de validación opcionales
- Serilog está configurado en ambas APIs para registro en consola/archivo

## Decisiones técnicas registradas en el repositorio

- **Contrato de paginación**: `GET /api/products?page={n}&pageSize={n}` devuelve `{ totalCount, items }`
- **Política de reintentos**: `OrderService` reintenta fallas HTTP transitorias de ProductService 3 veces con retroceso exponencial (`2^n` segundos)
- **Compensación de CQRS**: la solución usa intencionalmente servicios de aplicación enfocados en lugar de MediatR/CQRS para mantener la implementación ligera
- **Red de Docker**: los contenedores se comunican por nombre de servicio en `ordermanagement-network`; `orderservice` llega a `productservice` en `http://productservice:8080`
- **Brecha de health checks**: los health checks a nivel de compose se pospusieron porque aún no existe un endpoint `/health` ni un registro de health checks de ASP.NET Core

## Brechas conocidas / elementos extra no realizados

- **Sin pipeline de MediatR/CQRS**: la capa de aplicación usa app services directos en lugar de commands/queries/handlers
- **Sin endpoints de health checks aún**: ninguna API expone `/health`, y compose actualmente no realiza comprobaciones de salud del servicio
- **Sin pipeline de CI/CD**: todavía no existe automatización de build/test/deploy en el repositorio
- **Sin descubrimiento real de servicios ni capa de gateway**: la ejecución local y en contenedores depende de base URLs fijas y de Docker DNS, en lugar de un registro o gateway
