using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace OrderService.Api.Models;

public sealed record ApiErrorResponse(
    string CorrelationId,
    int StatusCode,
    string Message,
    DateTime TimestampUtc,
    Dictionary<string, string[]>? Errors);

internal static class ApiErrorResponseFactory
{
    public static BadRequestObjectResult CreateValidationErrorResponse(ActionContext context)
    {
        var errors = context.ModelState
            .Where(entry => entry.Value?.Errors.Count > 0)
            .ToDictionary(
                entry => entry.Key,
                entry => entry.Value!.Errors
                    .Select(error => string.IsNullOrWhiteSpace(error.ErrorMessage)
                        ? "The input was not valid."
                        : error.ErrorMessage)
                    .ToArray());

        return new BadRequestObjectResult(Create(
            context.HttpContext,
            StatusCodes.Status400BadRequest,
            "Validation failed.",
            errors));
    }

    public static ApiErrorResponse Create(
        HttpContext httpContext,
        int statusCode,
        string message,
        Dictionary<string, string[]>? errors = null)
    {
        var correlationIdHeader = httpContext.Request.Headers["X-Correlation-ID"].ToString();
        var correlationId = string.IsNullOrWhiteSpace(correlationIdHeader)
            ? Activity.Current?.Id ?? httpContext.TraceIdentifier
            : correlationIdHeader;

        return new ApiErrorResponse(
            correlationId,
            statusCode,
            message,
            DateTime.UtcNow,
            errors);
    }
}
