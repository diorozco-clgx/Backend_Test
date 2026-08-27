using System.Text.Json;
using FluentAssertions;
using FluentValidation;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging.Abstractions;
using ProductService.Api.Middleware;

namespace ProductService.Tests;

public sealed class ProductExceptionHandlingMiddlewareTests
{
    [Fact]
    public async Task InvokeAsync_WhenValidationExceptionIsThrown_WritesBadRequestResponse()
    {
        RequestDelegate next = _ => throw new ValidationException(
            [new FluentValidation.Results.ValidationFailure("Name", "Name is required.")]);
        var middleware = new ExceptionHandlingMiddleware(next, NullLogger<ExceptionHandlingMiddleware>.Instance);
        var context = CreateHttpContext("corr-123");

        await middleware.InvokeAsync(context);

        context.Response.StatusCode.Should().Be(StatusCodes.Status400BadRequest);
        var json = await ReadResponseJsonAsync(context);
        json.RootElement.GetProperty("correlationId").GetString().Should().Be("corr-123");
        json.RootElement.GetProperty("statusCode").GetInt32().Should().Be(StatusCodes.Status400BadRequest);
        json.RootElement.GetProperty("errors").GetProperty("Name")[0].GetString().Should().Be("Name is required.");
    }

    [Fact]
    public async Task InvokeAsync_WhenKeyNotFoundExceptionIsThrown_WritesNotFoundResponse()
    {
        RequestDelegate next = _ => throw new KeyNotFoundException("Product not found.");
        var middleware = new ExceptionHandlingMiddleware(next, NullLogger<ExceptionHandlingMiddleware>.Instance);
        var context = CreateHttpContext("corr-404");

        await middleware.InvokeAsync(context);

        context.Response.StatusCode.Should().Be(StatusCodes.Status404NotFound);
        var json = await ReadResponseJsonAsync(context);
        json.RootElement.GetProperty("message").GetString().Should().Be("Product not found.");
        json.RootElement.GetProperty("errors").ValueKind.Should().Be(JsonValueKind.Null);
    }

    [Fact]
    public async Task InvokeAsync_WhenNoExceptionIsThrown_InvokesNextDelegate()
    {
        var invoked = false;
        RequestDelegate next = _ =>
        {
            invoked = true;
            return Task.CompletedTask;
        };
        var middleware = new ExceptionHandlingMiddleware(next, NullLogger<ExceptionHandlingMiddleware>.Instance);
        var context = CreateHttpContext();

        await middleware.InvokeAsync(context);

        invoked.Should().BeTrue();
        context.Response.StatusCode.Should().Be(StatusCodes.Status200OK);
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
