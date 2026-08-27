🇪🇸 [Versión en español](test-plan.es.md)

# Test Plan — Product Service and Order Service

> 📌 Proactive: drafted from spec while Mal scaffolds the solution and before Zoe/Wash implement services — expect adjustments once real interfaces exist.

## Purpose

Define the minimum unit/integration-style repository test coverage needed for the Product Service and Order Service so implementation can be built to satisfy an 80%+ coverage target from the start.

## Assumptions

- Solution will follow Clean Architecture with separate API, Application, Infrastructure, and test projects for `ProductService.*` and `OrderService.*`.
- Controller tests will exercise ASP.NET Core actions directly with mocked dependencies.
- Service tests will mock repositories and downstream HTTP dependencies with Moq.
- Repository tests will use `Microsoft.EntityFrameworkCore.InMemory` only.
- Validation failures should return `400 Bad Request` with useful error details.
- Missing resources owned by the service should return `404 Not Found`.
- For `OrderService` create-order requests with nonexistent products, this plan prefers `400 Bad Request` (invalid order input). If implementation transparently surfaces downstream `404`, update controller/service assertions consistently.

## Required NuGet Packages

Minimum packages for each test project:

| Package | Purpose |
|---|---|
| `xunit` | Test framework |
| `xunit.runner.visualstudio` | Test discovery/execution in IDE and CLI |
| `Microsoft.NET.Test.Sdk` | Required test host |
| `Moq` | Mocking repositories and HTTP handlers |
| `FluentAssertions` | Readable assertions |
| `Microsoft.EntityFrameworkCore.InMemory` | Repository tests without a real database |
| `coverlet.collector` | Coverage collection for the 80% gate |

## Test Naming and Style

- Use AAA (Arrange, Act, Assert).
- Prefer `MethodName_Scenario_ExpectedResult`.
- One behavior per test.
- Assert both result and important side effects (repository call count, persisted children, retry exhaustion, etc.).

---

## Product Service

### 1) ProductController test plan

Recommended endpoints and expected status codes:

| Endpoint | Scenario | Expected |
|---|---|---|
| `GET /api/products?pageNumber={n}&pageSize={n}` | Valid pagination values | `200 OK` |
| `GET /api/products?pageNumber={n}&pageSize={n}` | `pageNumber <= 0` or `pageSize <= 0` | `400 Bad Request` |
| `GET /api/products?pageNumber={n}&pageSize={n}` | Page beyond available results | `200 OK` with empty collection |
| `GET /api/products/{id}` | Existing id | `200 OK` |
| `GET /api/products/{id}` | Missing id | `404 Not Found` |
| `GET /api/products/{id}` | Invalid route id format (if using `Guid`) | `400 Bad Request` |
| `POST /api/products` | Valid payload | `201 Created` |
| `POST /api/products` | Missing required `Name` | `400 Bad Request` |
| `POST /api/products` | `Price <= 0` | `400 Bad Request` |
| `POST /api/products` | Null body | `400 Bad Request` |
| `PUT /api/products/{id}` | Existing id + valid payload | `204 No Content` |
| `PUT /api/products/{id}` | Missing id | `404 Not Found` |
| `PUT /api/products/{id}` | Invalid payload (`Name` missing / `Price <= 0`) | `400 Bad Request` |
| `DELETE /api/products/{id}` | Existing id | `204 No Content` |
| `DELETE /api/products/{id}` | Missing id | `404 Not Found` |

Controller assertions should also verify:

- `CreatedAtAction`/location metadata for successful create.
- Validation errors are surfaced in `ModelState`/problem details.
- No repository/service call is made when model validation fails.

### 2) ProductService test plan

Focus: business rules and repository orchestration with Moq.

| Method area | Test cases |
|---|---|
| List/pagination | Returns requested page; passes page arguments to repository; returns empty result when repository has none |
| Get by id | Returns mapped product when found; returns null/domain not-found result when missing |
| Create | Accepts valid name + positive price; rejects missing/blank name; rejects zero or negative price; calls repository once on success only |
| Update | Updates existing product fields; rejects invalid name/price; returns not-found result when repository cannot locate entity; does not save when validation fails |
| Delete | Deletes existing product; returns not-found result when entity missing; does not call delete/save twice |

Repository mocking scenarios to include:

- Repository returns entity for get/update/delete happy path.
- Repository returns `null` for missing product.
- Repository `AddAsync`/`UpdateAsync`/`DeleteAsync` is invoked exactly once on success.
- Save/persist operation is not invoked when validation fails.

Validation cases:

- `Name` required: null, empty, whitespace.
- `Price` must be strictly positive: `0`, negative, positive decimal.

### 3) ProductRepository test plan

Use EF Core InMemory with a unique database name per test.

| Area | Test cases |
|---|---|
| Create | Added product is persisted and retrievable |
| Read | Existing product is returned by id; missing id returns null |
| Update | Modified values are saved correctly |
| Delete | Product is removed from store |
| Pagination | First page returns expected count/order; empty store returns empty list; out-of-range page returns empty list, not exception |
| Query edges | Page size of 1 behaves correctly; multiple pages preserve deterministic ordering |

Repository assertions should verify actual persisted state, not just method return values.

---

## Order Service

### 1) OrderController test plan

| Endpoint | Scenario | Expected |
|---|---|---|
| `GET /api/orders?pageNumber={n}&pageSize={n}` or `GET /api/orders` | Valid list request | `200 OK` |
| `GET /api/orders?pageNumber={n}&pageSize={n}` | `pageNumber <= 0` or `pageSize <= 0` (if paginated) | `400 Bad Request` |
| `GET /api/orders/{id}` | Existing id | `200 OK` |
| `GET /api/orders/{id}` | Missing id | `404 Not Found` |
| `POST /api/orders` | Valid order and sufficient stock | `201 Created` |
| `POST /api/orders` | Product service says product missing | Preferred `400 Bad Request`; acceptable alternative `404 Not Found` if contract intentionally passes through downstream absence |
| `POST /api/orders` | Product exists but stock insufficient | `400 Bad Request` |
| `POST /api/orders` | Invalid body (no items, invalid quantity, null customer data if required) | `400 Bad Request` |
| `PATCH /api/orders/{id}/status` or `PUT /api/orders/{id}/status` | Existing id + valid status transition | `204 No Content` |
| `PATCH /api/orders/{id}/status` or `PUT /api/orders/{id}/status` | Missing order | `404 Not Found` |
| `PATCH /api/orders/{id}/status` or `PUT /api/orders/{id}/status` | Invalid status transition/payload | `400 Bad Request` |

Controller-level checks:

- `CreatedAtAction` metadata for create.
- Problem details/message for insufficient stock and nonexistent product.
- Model validation short-circuits before service invocation.

### 2) OrderService test plan

Focus: business rules, downstream Product Service HTTP calls, retries/timeouts, and amount calculation.

#### Mocked `HttpClient` scenarios

Mock `HttpMessageHandler` (commonly with `Moq.Protected`) and inject `HttpClient` into the Product Service client used by `OrderService`.

| Scenario | Expected behavior |
|---|---|
| Product lookup succeeds | Order creation continues |
| Product lookup returns `404` | Service returns validation/not-found business result; order is not persisted |
| Product lookup times out transiently then succeeds within retry policy | Service succeeds and persists once |
| Product lookup keeps timing out until Polly retry policy is exhausted | Service returns failure/throws domain exception; order is not persisted |
| Product lookup returns malformed/empty payload | Service treats it as failure and does not persist |

#### Business-rule cases

| Area | Test cases |
|---|---|
| Total amount calculation | Sums `unitPrice * quantity` across all items; handles decimals correctly |
| Stock validation | Rejects any line where requested quantity exceeds available stock |
| Product existence | Rejects orders referencing products missing from Product Service |
| Empty order | Rejects orders with zero items |
| Status update | Allows valid transition; rejects invalid transition if workflow rules exist; returns not-found when order missing |
| Persistence orchestration | Saves order only after all product validations pass |

Critical assertions:

- Repository is never called to persist invalid orders.
- Retry policy stops after configured attempts.
- Total amount stored on the order matches calculated item total.

### 3) OrderRepository test plan

Use EF Core InMemory and verify parent/child persistence.

| Area | Test cases |
|---|---|
| Create | Order with multiple items is persisted |
| Read | Retrieved order includes all child items |
| Update | Status changes are saved |
| Delete | Order removal deletes or detaches children according to chosen model |
| List | Multiple orders can be retrieved deterministically |
| Missing order | Query by unknown id returns null |

Persistence-specific checks:

- Item count and item field values survive save/reload.
- Foreign key/order relationship remains correct after persistence.

---

## Coverage Checklist for 80% Minimum

Use this as the implementation-ready checklist:

- [ ] ProductController: happy path for every endpoint
- [ ] ProductController: invalid pagination, validation, and 404 paths
- [ ] ProductService: create/get/update/delete happy paths
- [ ] ProductService: name-required and positive-price validation failures
- [ ] ProductService: repository-null/not-found paths
- [ ] ProductRepository: CRUD persistence
- [ ] ProductRepository: empty and out-of-range pagination
- [ ] OrderController: create/list/get/status-update happy paths
- [ ] OrderController: insufficient stock, nonexistent product, invalid payload, missing order
- [ ] OrderService: downstream product success
- [ ] OrderService: downstream `404`
- [ ] OrderService: timeout + Polly retry exhausted
- [ ] OrderService: retry-then-success transient recovery
- [ ] OrderService: total amount calculation
- [ ] OrderService: stock validation prevents persistence
- [ ] OrderRepository: CRUD with item persistence
- [ ] OrderRepository: retrieving orders includes child items

If coverage is below 80% after the above, first inspect untested exception/not-found branches before adding broad low-value tests.

---

## AAA Example Tests (illustrative; adapt names once interfaces exist)

### ProductController example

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

### ProductService example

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

### ProductRepository example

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

### OrderController example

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

### OrderService example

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

### OrderRepository example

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

## Recommended follow-up once scaffolding exists

1. Create one test project per service, or separate unit/repository test projects if the solution layout prefers it.
2. Lock endpoint contracts early so controller tests do not churn.
3. Centralize builders/fixtures for product/order entities and HTTP payloads.
4. Add coverage collection to the default test command before implementation is considered complete.

## Actual Implementation Notes

- `ProductsController` uses `page` and `pageSize` query parameters, not `pageNumber`.
- Product bad-request and not-found HTTP responses are produced by centralized exception middleware / `ApiBehaviorOptions`; direct controller unit tests therefore assert success result types and exception propagation for invalid paths.
- `ProductsController.UpdateProduct` returns `200 OK` with the updated `ProductDto` payload, matching Zoe's implementation decision and not the earlier draft `204 No Content`.
- `ProductService.Tests` now includes a lightweight `/health` endpoint test that hosts the actual `ProductDbContext` health check against an in-memory SQLite database and asserts `GET /health` returns `200 OK`.
- `OrdersController.GetOrders` is not paginated in the current implementation; it returns `200 OK` with `IReadOnlyList<OrderDto>`.
- `OrdersController` now dispatches through `IMediator`; controller tests mock `IMediator` and verify the correct `GetOrdersQuery`, `GetOrderByIdQuery`, `CreateOrderCommand`, and `UpdateOrderStatusCommand` are sent.
- `OrdersController.UpdateOrderStatus` is `PUT /api/orders/{id}/status` and returns `200 OK` with the updated order body.
- Order business-rule coverage now targets the MediatR handlers directly (`CreateOrderCommandHandler`, `UpdateOrderStatusCommandHandler`, `GetOrdersQueryHandler`, `GetOrderByIdQueryHandler`), while `OrderAppService` tests focus on mediator delegation and the thin compatibility fallback path.
- `OrderService.Tests` now includes a lightweight `/health` endpoint test that hosts the actual `OrderDbContext` health check against an in-memory SQLite database and asserts `GET /health` returns `200 OK`.
- `OrderAppService.CreateAsync` validates product existence/stock through `IProductServiceClient`, but calculates `TotalAmount` from the request item `UnitPrice` values rather than downstream product prices.
- `OrderRepository` exposes add/read/update/list operations only; there is no delete method in the current repository contract, so repository coverage focuses on the implemented surface area plus child-item persistence.
