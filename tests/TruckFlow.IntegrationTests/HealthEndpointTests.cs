
using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace TruckFlow.IntegrationTests;

public sealed class HealthEndpointTests
    : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public HealthEndpointTests(
        WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task GetHealth_ShouldReturnHealthyResponse()
    {
        // Arrange
        const string url = "/api/health";

        // Act
        using var response = await _client.GetAsync(url);

        // Assert
        Assert.Equal(
            HttpStatusCode.OK,
            response.StatusCode);

        var content = await response.Content
            .ReadAsStringAsync();

        using var json = JsonDocument.Parse(content);

        Assert.Equal(
            "TruckFlow",
            json.RootElement
                .GetProperty("application")
                .GetString());

        Assert.Equal(
            "Healthy",
            json.RootElement
                .GetProperty("status")
                .GetString());
    }
}
