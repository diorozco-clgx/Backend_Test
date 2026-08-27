using System.Net;
using FluentAssertions;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using ProductService.Infrastructure.Persistence;

namespace ProductService.Tests;

public sealed class HealthCheckTests
{
    [Fact]
    public async Task GetHealth_WhenDbCheckPasses_ReturnsOk()
    {
        await using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();

        var builder = WebApplication.CreateBuilder();
        builder.WebHost.UseTestServer();
        builder.Services.AddHealthChecks().AddDbContextCheck<ProductDbContext>();
        builder.Services.AddDbContext<ProductDbContext>(options => options.UseSqlite(connection));

        await using var app = builder.Build();
        await using (var scope = app.Services.CreateAsyncScope())
        {
            var dbContext = scope.ServiceProvider.GetRequiredService<ProductDbContext>();
            await dbContext.Database.EnsureCreatedAsync();
        }

        app.MapHealthChecks("/health");
        await app.StartAsync();

        var response = await app.GetTestClient().GetAsync("/health");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }
}
