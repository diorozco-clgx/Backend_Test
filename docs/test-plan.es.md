🇺🇸 [English version](test-plan.md)

# Plan de pruebas — Product Service and Order Service

> 📌 Proactivo: redactado a partir de la especificación mientras Mal estructura la solución y antes de que Zoe/Wash implementen los servicios; se esperan ajustes una vez que existan las interfaces reales.

## Propósito

Definir la cobertura mínima de pruebas unitarias y de repositorio con estilo de integración necesaria para Product Service y Order Service, de modo que la implementación pueda construirse desde el inicio para cumplir con una meta de cobertura de 80%+.

## Supuestos

- La solución seguirá Clean Architecture con proyectos separados de API, Application, Infrastructure y pruebas para `ProductService.*` y `OrderService.*`.
- Las pruebas de controladores ejercitarán directamente las acciones de ASP.NET Core con dependencias simuladas.
- Las pruebas de servicios simularán repositorios y dependencias HTTP aguas abajo con Moq.
- Las pruebas de repositorio usarán únicamente `Microsoft.EntityFrameworkCore.InMemory`.
- Las fallas de validación deben devolver `400 Bad Request` con detalles de error útiles.
- Los recursos faltantes que pertenezcan al servicio deben devolver `404 Not Found`.
- Para solicitudes de creación de pedidos en `OrderService` con productos inexistentes, este plan prefiere `400 Bad Request` (entrada de pedido inválida). Si la implementación expone de forma transparente el `404` aguas abajo, actualiza de forma consistente las aserciones del controlador/servicio.

## Paquetes NuGet requeridos

Paquetes mínimos para cada proyecto de pruebas:

| Paquete | Propósito |
|---|---|
| `xunit` | Framework de pruebas |
| `xunit.runner.visualstudio` | Detección/ejecución de pruebas en IDE y CLI |
| `Microsoft.NET.Test.Sdk` | Host de pruebas requerido |
| `Moq` | Simulación de repositorios y controladores HTTP |
| `FluentAssertions` | Aserciones legibles |
| `Microsoft.EntityFrameworkCore.InMemory` | Pruebas de repositorio sin una base de datos real |
| `coverlet.collector` | Recolección de cobertura para la compuerta del 80% |

## Nomenclatura y estilo de pruebas

- Usa AAA (Arrange, Act, Assert).
- Prefiere `MethodName_Scenario_ExpectedResult`.
- Un comportamiento por prueba.
- Verifica tanto el resultado como los efectos secundarios importantes (conteo de llamadas al repositorio, hijos persistidos, agotamiento de reintentos, etc.).

---

## Product Service

### 1) Plan de pruebas de ProductController

Endpoints recomendados y códigos de estado esperados:

| Endpoint | Escenario | Esperado |
|---|---|---|
| `GET /api/products?pageNumber={n}&pageSize={n}` | Valores de paginación válidos | `200 OK` |
| `GET /api/products?pageNumber={n}&pageSize={n}` | `pageNumber <= 0` o `pageSize <= 0` | `400 Bad Request` |
| `GET /api/products?pageNumber={n}&pageSize={n}` | Página más allá de los resultados disponibles | `200 OK` con colección vacía |
| `GET /api/products/{id}` | Id existente | `200 OK` |
| `GET /api/products/{id}` | Id faltante | `404 Not Found` |
| `GET /api/products/{id}` | Formato de id de ruta inválido (si usa `Guid`) | `400 Bad Request` |
| `POST /api/products` | Payload válido | `201 Created` |
| `POST /api/products` | `Name` requerido faltante | `400 Bad Request` |
| `POST /api/products` | `Price <= 0` | `400 Bad Request` |
| `POST /api/products` | Cuerpo nulo | `400 Bad Request` |
| `PUT /api/products/{id}` | Id existente + payload válido | `204 No Content` |
| `PUT /api/products/{id}` | Id faltante | `404 Not Found` |
| `PUT /api/products/{id}` | Payload inválido (`Name` faltante / `Price <= 0`) | `400 Bad Request` |
| `DELETE /api/products/{id}` | Id existente | `204 No Content` |
| `DELETE /api/products/{id}` | Id faltante | `404 Not Found` |

Las aserciones del controlador también deben verificar:

- Metadatos de `CreatedAtAction`/ubicación para una creación exitosa.
- Que los errores de validación se expongan en `ModelState`/problem details.
- Que no se haga ninguna llamada al repositorio/servicio cuando falle la validación del modelo.

### 2) Plan de pruebas de ProductService

Enfoque: reglas de negocio y orquestación del repositorio con Moq.

| Área del método | Casos de prueba |
|---|---|
| Lista/paginación | Devuelve la página solicitada; pasa los argumentos de página al repositorio; devuelve un resultado vacío cuando el repositorio no tiene datos |
| Obtener por id | Devuelve el producto mapeado cuando existe; devuelve null/resultado de no encontrado de dominio cuando falta |
| Create | Acepta nombre válido + precio positivo; rechaza nombre faltante/en blanco; rechaza precio cero o negativo; llama al repositorio solo una vez en caso de éxito |
| Update | Actualiza los campos del producto existente; rechaza nombre/precio inválidos; devuelve resultado de no encontrado cuando el repositorio no puede ubicar la entidad; no guarda cuando falla la validación |
| Delete | Elimina el producto existente; devuelve resultado de no encontrado cuando falta la entidad; no llama a delete/save dos veces |

Escenarios de simulación del repositorio que se deben incluir:

- El repositorio devuelve una entidad para la ruta feliz de get/update/delete.
- El repositorio devuelve `null` para un producto faltante.
- `AddAsync`/`UpdateAsync`/`DeleteAsync` del repositorio se invoca exactamente una vez en caso de éxito.
- La operación de guardado/persistencia no se invoca cuando falla la validación.

Casos de validación:

- `Name` requerido: null, vacío, solo espacios en blanco.
- `Price` debe ser estrictamente positivo: `0`, negativo, decimal positivo.

### 3) Plan de pruebas de ProductRepository

Usa EF Core InMemory con un nombre de base de datos único por prueba.

| Área | Casos de prueba |
|---|---|
| Create | El producto agregado se persiste y se puede recuperar |
| Read | El producto existente se devuelve por id; un id faltante devuelve null |
| Update | Los valores modificados se guardan correctamente |
| Delete | El producto se elimina del almacén |
| Pagination | La primera página devuelve el conteo/orden esperado; un almacén vacío devuelve una lista vacía; una página fuera de rango devuelve una lista vacía, no una excepción |
| Query edges | Un tamaño de página de 1 se comporta correctamente; múltiples páginas conservan un orden determinista |

Las aserciones del repositorio deben verificar el estado persistido real, no solo los valores devueltos por el método.

---

## Order Service

### 1) Plan de pruebas de OrderController

| Endpoint | Escenario | Esperado |
|---|---|---|
| `GET /api/orders?pageNumber={n}&pageSize={n}` o `GET /api/orders` | Solicitud de listado válida | `200 OK` |
| `GET /api/orders?pageNumber={n}&pageSize={n}` | `pageNumber <= 0` o `pageSize <= 0` (si está paginado) | `400 Bad Request` |
| `GET /api/orders/{id}` | Id existente | `200 OK` |
| `GET /api/orders/{id}` | Id faltante | `404 Not Found` |
| `POST /api/orders` | Pedido válido y stock suficiente | `201 Created` |
| `POST /api/orders` | El servicio de productos indica que el producto no existe | Se prefiere `400 Bad Request`; una alternativa aceptable es `404 Not Found` si el contrato expone intencionalmente la ausencia aguas abajo |
| `POST /api/orders` | El producto existe pero el stock es insuficiente | `400 Bad Request` |
| `POST /api/orders` | Cuerpo inválido (sin items, cantidad inválida, datos de cliente nulos si son requeridos) | `400 Bad Request` |
| `PATCH /api/orders/{id}/status` o `PUT /api/orders/{id}/status` | Id existente + transición de estado válida | `204 No Content` |
| `PATCH /api/orders/{id}/status` o `PUT /api/orders/{id}/status` | Pedido faltante | `404 Not Found` |
| `PATCH /api/orders/{id}/status` o `PUT /api/orders/{id}/status` | Transición de estado/payload inválido | `400 Bad Request` |

Verificaciones a nivel de controlador:

- Metadatos de `CreatedAtAction` para la creación.
- Problem details/mensaje para stock insuficiente y producto inexistente.
- La validación del modelo corta la ejecución antes de invocar el servicio.

### 2) Plan de pruebas de OrderService

Enfoque: reglas de negocio, llamadas HTTP aguas abajo a Product Service, reintentos/timeouts y cálculo de montos.

#### Escenarios simulados de `HttpClient`

Simula `HttpMessageHandler` (comúnmente con `Moq.Protected`) e inyecta `HttpClient` en el cliente de Product Service usado por `OrderService`.

| Escenario | Comportamiento esperado |
|---|---|
| La búsqueda del producto tiene éxito | La creación del pedido continúa |
| La búsqueda del producto devuelve `404` | El servicio devuelve un resultado de validación/no encontrado de negocio; el pedido no se persiste |
| La búsqueda del producto presenta timeout transitorio y luego tiene éxito dentro de la política de reintentos | El servicio tiene éxito y persiste una vez |
| La búsqueda del producto sigue presentando timeout hasta que la política de reintentos de Polly se agota | El servicio devuelve una falla/lanza una excepción de dominio; el pedido no se persiste |
| La búsqueda del producto devuelve un payload vacío o malformado | El servicio lo trata como una falla y no persiste |

#### Casos de reglas de negocio

| Área | Casos de prueba |
|---|---|
| Cálculo del monto total | Suma `unitPrice * quantity` en todos los items; maneja correctamente los decimales |
| Validación de stock | Rechaza cualquier línea donde la cantidad solicitada exceda el stock disponible |
| Existencia del producto | Rechaza pedidos que referencian productos faltantes en Product Service |
| Pedido vacío | Rechaza pedidos con cero items |
| Actualización de estado | Permite una transición válida; rechaza una transición inválida si existen reglas de flujo; devuelve no encontrado cuando falta el pedido |
| Orquestación de persistencia | Guarda el pedido solo después de que todas las validaciones de productos hayan pasado |

Aserciones críticas:

- Nunca se llama al repositorio para persistir pedidos inválidos.
- La política de reintentos se detiene después de los intentos configurados.
- El monto total almacenado en el pedido coincide con el total calculado de los items.

### 3) Plan de pruebas de OrderRepository

Usa EF Core InMemory y verifica la persistencia padre/hijo.

| Área | Casos de prueba |
|---|---|
| Create | Se persiste un pedido con múltiples items |
| Read | El pedido recuperado incluye todos los items hijo |
| Update | Los cambios de estado se guardan |
| Delete | La eliminación del pedido elimina o desacopla los hijos según el modelo elegido |
| List | Múltiples pedidos se pueden recuperar de forma determinista |
| Pedido faltante | La consulta por un id desconocido devuelve null |

Verificaciones específicas de persistencia:

- El conteo de items y los valores de sus campos sobreviven al guardado/recarga.
- La clave foránea/relación del pedido permanece correcta después de la persistencia.

---

## Lista de verificación de cobertura para el mínimo de 80%

Úsalo como lista de verificación lista para implementación:

- [ ] ProductController: ruta feliz para cada endpoint
- [ ] ProductController: rutas de paginación inválida, validación y 404
- [ ] ProductService: rutas felices de create/get/update/delete
- [ ] ProductService: fallas de validación por nombre requerido y precio positivo
- [ ] ProductService: rutas de repositorio-null/no encontrado
- [ ] ProductRepository: persistencia CRUD
- [ ] ProductRepository: paginación vacía y fuera de rango
- [ ] OrderController: rutas felices de create/list/get/status-update
- [ ] OrderController: stock insuficiente, producto inexistente, payload inválido, pedido faltante
- [ ] OrderService: éxito del producto aguas abajo
- [ ] OrderService: `404` aguas abajo
- [ ] OrderService: timeout + agotamiento de reintentos de Polly
- [ ] OrderService: recuperación transitoria con reintento y luego éxito
- [ ] OrderService: cálculo del monto total
- [ ] OrderService: la validación de stock evita la persistencia
- [ ] OrderRepository: CRUD con persistencia de items
- [ ] OrderRepository: recuperar pedidos incluye items hijo

Si la cobertura queda por debajo de 80% después de lo anterior, primero inspecciona ramas no probadas de excepción/no encontrado antes de agregar pruebas amplias de poco valor.

---

## Pruebas de ejemplo AAA (ilustrativas; adapta los nombres una vez que existan las interfaces)

### Ejemplo de ProductController

```csharp
[Fact]
public async Task CreateProduct_WithValidData_ReturnsCreatedResult()
{
    // Arrange
    var command = new CreateProductRequest("Keyboard", 99.99m);
    var created = new ProductDto(Guid.NewGuid(), "Keyboard", 99.99m);

    productServiceMock
        .Setup(x => x.CreateAsync(command, It.IsAny<CancellationToken>()))
        .ReturnsAsync(created);

    var controller = new ProductController(productServiceMock.Object);

    // Act
    var result = await controller.CreateProduct(command, CancellationToken.None);

    // Assert
    result.Result.Should().BeOfType<CreatedAtActionResult>();
    productServiceMock.Verify(x => x.CreateAsync(command, It.IsAny<CancellationToken>()), Times.Once);
}
```

### Ejemplo de ProductService

```csharp
[Fact]
public async Task CreateProduct_WithPositivePriceAndName_CallsRepository()
{
    // Arrange
    var request = new CreateProductRequest("Mouse", 25m);
    var repository = new Mock<IProductRepository>();
    var service = new ProductService(repository.Object);

    // Act
    var result = await service.CreateAsync(request, CancellationToken.None);

    // Assert
    result.Name.Should().Be("Mouse");
    repository.Verify(x => x.AddAsync(It.IsAny<Product>(), It.IsAny<CancellationToken>()), Times.Once);
}
```

### Ejemplo de ProductRepository

```csharp
[Fact]
public async Task GetPagedAsync_WithOutOfRangePage_ReturnsEmptyCollection()
{
    // Arrange
    await using var dbContext = TestDbContextFactory.Create();
    var repository = new ProductRepository(dbContext);

    // Act
    var result = await repository.GetPagedAsync(pageNumber: 99, pageSize: 10, CancellationToken.None);

    // Assert
    result.Should().BeEmpty();
}
```

### Ejemplo de OrderController

```csharp
[Fact]
public async Task CreateOrder_WithInsufficientStock_ReturnsBadRequest()
{
    // Arrange
    var request = new CreateOrderRequest(/* valid customer */, new[] { new CreateOrderItemRequest(productId, 10) });

    orderServiceMock
        .Setup(x => x.CreateAsync(request, It.IsAny<CancellationToken>()))
        .ThrowsAsync(new BusinessRuleException("Insufficient stock"));

    var controller = new OrderController(orderServiceMock.Object);

    // Act
    var result = await controller.CreateOrder(request, CancellationToken.None);

    // Assert
    result.Result.Should().BeOfType<BadRequestObjectResult>();
}
```

### Ejemplo de OrderService

```csharp
[Fact]
public async Task CreateOrder_WhenProductServiceTimesOutAfterRetries_ThrowsBusinessException()
{
    // Arrange
    var httpClient = ProductHttpClientFactory.CreateTimeoutingClient();
    var repository = new Mock<IOrderRepository>();
    var service = new OrderService(repository.Object, httpClient, retryPolicy);

    // Act
    Func<Task> act = () => service.CreateAsync(validRequest, CancellationToken.None);

    // Assert
    await act.Should().ThrowAsync<BusinessRuleException>();
    repository.Verify(x => x.AddAsync(It.IsAny<Order>(), It.IsAny<CancellationToken>()), Times.Never);
}
```

### Ejemplo de OrderRepository

```csharp
[Fact]
public async Task CreateOrder_WithItems_PersistsOrderAndChildren()
{
    // Arrange
    await using var dbContext = TestDbContextFactory.Create();
    var repository = new OrderRepository(dbContext);
    var order = OrderTestBuilder.WithTwoItems();

    // Act
    await repository.AddAsync(order, CancellationToken.None);
    await dbContext.SaveChangesAsync(CancellationToken.None);
    var persisted = await repository.GetByIdAsync(order.Id, CancellationToken.None);

    // Assert
    persisted.Should().NotBeNull();
    persisted!.Items.Should().HaveCount(2);
}
```

---

## Seguimiento recomendado una vez que exista la estructura base

1. Crea un proyecto de pruebas por servicio, o proyectos separados de pruebas unitarias/de repositorio si la estructura de la solución así lo prefiere.
2. Define pronto los contratos de endpoints para que las pruebas de controladores no cambien constantemente.
3. Centraliza builders/fixtures para entidades product/order y payloads HTTP.
4. Agrega la recolección de cobertura al comando de pruebas predeterminado antes de considerar completa la implementación.

## Notas de implementación reales

- `ProductsController` usa parámetros de consulta `page` y `pageSize`, no `pageNumber`.
- Las respuestas HTTP bad-request y not-found de productos se producen mediante middleware de excepciones centralizado / `ApiBehaviorOptions`; por lo tanto, las pruebas unitarias directas del controlador verifican tipos de resultado exitoso y propagación de excepciones para rutas inválidas.
- `ProductsController.UpdateProduct` devuelve `200 OK` con el payload actualizado de `ProductDto`, alineado con la decisión de implementación de Zoe y no con el borrador anterior de `204 No Content`.
- `ProductService.Tests` ahora incluye una prueba ligera del endpoint `/health` que hospeda el health check real de `ProductDbContext` sobre una base SQLite en memoria y verifica que `GET /health` devuelve `200 OK`.
- `OrdersController.GetOrders` no está paginado en la implementación actual; devuelve `200 OK` con `IReadOnlyList<OrderDto>`.
- `OrdersController` ahora despacha mediante `IMediator`; las pruebas del controlador simulan `IMediator` y verifican que se envían `GetOrdersQuery`, `GetOrderByIdQuery`, `CreateOrderCommand` y `UpdateOrderStatusCommand`.
- `OrdersController.UpdateOrderStatus` es `PUT /api/orders/{id}/status` y devuelve `200 OK` con el cuerpo actualizado del pedido.
- La cobertura de reglas de negocio de pedidos ahora apunta directamente a los handlers de MediatR (`CreateOrderCommandHandler`, `UpdateOrderStatusCommandHandler`, `GetOrdersQueryHandler`, `GetOrderByIdQueryHandler`), mientras que las pruebas de `OrderAppService` se enfocan en la delegación al mediator y la ruta de compatibilidad delgada.
- `OrderService.Tests` ahora incluye una prueba ligera del endpoint `/health` que hospeda el health check real de `OrderDbContext` sobre una base SQLite en memoria y verifica que `GET /health` devuelve `200 OK`.
- `OrderAppService.CreateAsync` valida existencia/stock del producto mediante `IProductServiceClient`, pero calcula `TotalAmount` a partir de los valores `UnitPrice` de los items de la solicitud en lugar de los precios aguas abajo del producto.
- `OrderRepository` expone solo operaciones de add/read/update/list; no existe un método delete en el contrato actual del repositorio, por lo que la cobertura del repositorio se enfoca en la superficie implementada más la persistencia de items hijo.
