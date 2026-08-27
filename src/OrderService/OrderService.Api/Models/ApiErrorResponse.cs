namespace OrderService.Api.Models;

public sealed record ApiErrorResponse(
    string CorrelationId,
    int StatusCode,
    string Message,
    DateTime TimestampUtc,
    Dictionary<string, string[]>? Errors);
