using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace TruckFlow.IntegrationTests.Loads;

public sealed class LoadValidationTests
    : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public LoadValidationTests(
        WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Search_WithInvalidPage_ShouldReturnProblemDetails()
    {
        using var response = await _client.GetAsync(
            "/api/loads?page=0");

        Assert.Equal(
            HttpStatusCode.BadRequest,
            response.StatusCode);

        var content = await response.Content
            .ReadAsStringAsync();

        using var document = JsonDocument.Parse(content);

        var root = document.RootElement;

        Assert.Equal(
            400,
            root.GetProperty("status").GetInt32());

        Assert.Equal(
            "Request.Invalid",
            root.GetProperty("code").GetString());

        Assert.True(
            root.TryGetProperty("traceId", out _));

        Assert.True(
            root.TryGetProperty("errors", out var errors));

        Assert.True(
            errors.TryGetProperty("Page", out _));
    }

    [Fact]
    public async Task Health_ShouldReturnRequestIdHeader()
    {
        using var response = await _client.GetAsync(
            "/api/health");

        Assert.Equal(
            HttpStatusCode.OK,
            response.StatusCode);

        Assert.True(
            response.Headers.Contains("X-Request-Id"));
    }
}