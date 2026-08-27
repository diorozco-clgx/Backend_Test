using System.Text.Json;
using FluentAssertions;
using FluentValidation;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging.Abstractions;
using OrderService.Api.Middleware;

namespace OrderService.Tests;

public sealed class OrderExceptionHandlingMiddlewareTests
{
    [Fact]
    public async Task InvokeAsync_WhenValidationExceptionIsThrown_WritesBadRequestResponse()
    {
        RequestDelegate next = _ => throw new ValidationException(
            [new FluentValidation.Results.ValidationFailure("Status", "Invalid status.")]);
        var middleware = new ExceptionHandlingMiddleware(next, NullLogger<ExceptionHandlingMiddleware>.Instance);
        var context = CreateHttpContext("order-corr-1");

        await middleware.InvokeAsync(context);

        context.Response.StatusCode.Should().Be(StatusCodes.Status400BadRequest);
        var json = await ReadResponseJsonAsync(context);
        json.RootElement.GetProperty("correlationId").GetString().Should().Be("order-corr-1");
        json.RootElement.GetProperty("errors").GetProperty("Status")[0].GetString().Should().Be("Invalid status.");
    }

    [Fact]
    public async Task InvokeAsync_WhenArgumentExceptionIsThrown_WritesBadRequestResponse()
    {
        RequestDelegate next = _ => throw new ArgumentException("Bad request.");
        var middleware = new ExceptionHandlingMiddleware(next, NullLogger<ExceptionHandlingMiddleware>.Instance);
        var context = CreateHttpContext("order-corr-2");

        await middleware.InvokeAsync(context);

        context.Response.StatusCode.Should().Be(StatusCodes.Status400BadRequest);
        var json = await ReadResponseJsonAsync(context);
        json.RootElement.GetProperty("message").GetString().Should().Be("Bad request.");
        json.RootElement.GetProperty("errors").ValueKind.Should().Be(JsonValueKind.Null);
    }

    [Fact]
    public async Task InvokeAsync_WhenUnhandledExceptionIsThrown_WritesServerErrorResponse()
    {
        RequestDelegate next = _ => throw new InvalidOperationException("Boom");
        var middleware = new ExceptionHandlingMiddleware(next, NullLogger<ExceptionHandlingMiddleware>.Instance);
        var context = CreateHttpContext();

        await middleware.InvokeAsync(context);

        context.Response.StatusCode.Should().Be(StatusCodes.Status500InternalServerError);
        var json = await ReadResponseJsonAsync(context);
        json.RootElement.GetProperty("message").GetString().Should().Be("An unexpected error occurred.");
        json.RootElement.GetProperty("correlationId").GetString().Should().NotBeNullOrWhiteSpace();
    }
    private static DefaultHttpContext CreateHttpContext(string? correlationId = null)
    {
        var context = new DefaultHttpContext();
        context.Response.Body = new MemoryStream();

        if (!string.IsNullOrWhiteSpace(correlationId))
        {
            context.Request.Headers["X-Correlation-ID"] = correlationId;
        }

        return context;
    }

    private static async Task<JsonDocument> ReadResponseJsonAsync(HttpContext context)
    {
        context.Response.Body.Position = 0;
        return await JsonDocument.ParseAsync(context.Response.Body);
    }
}
