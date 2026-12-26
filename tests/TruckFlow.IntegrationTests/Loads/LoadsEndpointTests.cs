using System.Net;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace TruckFlow.IntegrationTests.Loads;

public sealed class LoadsEndpointTests
    : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public LoadsEndpointTests(
        WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    [Theory]
    [InlineData("/api/loads?page=0")]
    [InlineData("/api/loads?pageSize=101")]
    [InlineData("/api/loads?originCityId=-1")]
    [InlineData("/api/loads?maxWeight=-100")]
    [InlineData("/api/loads?minPrice=500&maxPrice=100")]
    public async Task Search_WithInvalidQuery_ShouldReturn400(
        string url)
    {
        using var response = await _client.GetAsync(url);

        Assert.Equal(
            HttpStatusCode.BadRequest,
            response.StatusCode);
    }
}