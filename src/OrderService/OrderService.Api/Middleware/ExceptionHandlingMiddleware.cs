using System.Diagnostics;
using FluentValidation;

namespace OrderService.Api.Middleware;

internal sealed class ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (Exception exception)
        {
            var correlationIdHeader = context.Request.Headers["X-Correlation-ID"].ToString();
            var correlationId = string.IsNullOrWhiteSpace(correlationIdHeader)
                ? Activity.Current?.Id ?? context.TraceIdentifier
                : correlationIdHeader;

            var (statusCode, message, errors) = MapException(exception);

            logger.LogError(exception, "Unhandled exception with correlation id {CorrelationId}", correlationId);

            context.Response.StatusCode = statusCode;
            context.Response.ContentType = "application/json";

            var response = new ErrorResponse(
                correlationId,
                statusCode,
                message,
                DateTime.UtcNow,
                errors);

            await context.Response.WriteAsJsonAsync(response);
        }
    }

    private static (int StatusCode, string Message, Dictionary<string, string[]>? Errors) MapException(Exception exception)
    {
        return exception switch
        {
            ValidationException validationException => (
                StatusCodes.Status400BadRequest,
                "Validation failed.",
                validationException.Errors
                    .GroupBy(error => error.PropertyName)
                    .ToDictionary(
                        grouping => grouping.Key,
                        grouping => grouping.Select(error => error.ErrorMessage).ToArray())),
            ArgumentException => (StatusCodes.Status400BadRequest, exception.Message, null),
            KeyNotFoundException => (StatusCodes.Status404NotFound, exception.Message, null),
            _ => (StatusCodes.Status500InternalServerError, "An unexpected error occurred.", null)
        };
    }

    private sealed record ErrorResponse(
        string CorrelationId,
        int StatusCode,
        string Message,
        DateTime TimestampUtc,
        Dictionary<string, string[]>? Errors);
}
