namespace ProductService.Application.Models;

public sealed record PagedResult<T>(int TotalCount, IReadOnlyList<T> Items);
