using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OrderService.Api.Models;

namespace OrderService.Tests;

public sealed class ApiErrorResponseFactoryTests
{
    [Fact]
    public void CreateValidationErrorResponse_WhenModelStateIsInvalid_ReturnsApiErrorResponse()
    {
        var httpContext = new DefaultHttpContext();
        httpContext.Request.Headers["X-Correlation-ID"] = "order-validation-corr";
        var actionContext = new ActionContext
        {
            HttpContext = httpContext
        };
        actionContext.ModelState.AddModelError("Items[0].Quantity", "Quantity must be greater than zero.");

        var result = ApiErrorResponseFactory.CreateValidationErrorResponse(actionContext);

        var badRequestResult = result.Should().BeOfType<BadRequestObjectResult>().Subject;
        badRequestResult.StatusCode.Should().Be(StatusCodes.Status400BadRequest);
        var response = badRequestResult.Value.Should().BeOfType<ApiErrorResponse>().Subject;
        response.CorrelationId.Should().Be("order-validation-corr");
        response.StatusCode.Should().Be(StatusCodes.Status400BadRequest);
        response.Message.Should().Be("Validation failed.");
        response.Errors.Should().NotBeNull();
        response.Errors!["Items[0].Quantity"].Should().ContainSingle().Which.Should().Be("Quantity must be greater than zero.");
    }
}
