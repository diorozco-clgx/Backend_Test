namespace ProductService.Api.Middleware;

internal sealed record ErrorResponse(
    string CorrelationId,
    int StatusCode,
    string Message,
    DateTime TimestampUtc,
    Dictionary<string, string[]>? Errors);
