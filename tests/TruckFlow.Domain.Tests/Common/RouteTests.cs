
using TruckFlow.Domain.Common;
using TruckFlow.Domain.Exceptions;
using Xunit;

namespace TruckFlow.Domain.Tests.Common;

public sealed class RouteTests
{
    [Fact]
    public void Create_WithValidCities_ShouldSucceed()
    {
        var route = new Route(1, 2);

        Assert.Equal(1, route.OriginCityId);
        Assert.Equal(2, route.DestinationCityId);
    }

    [Theory]
    [InlineData(0, 2)]
    [InlineData(-1, 2)]
    public void Create_WithInvalidOrigin_ShouldThrowException(
        int origin,
        int destination)
    {
        var exception = Assert.Throws<DomainException>(
            () => new Route(origin, destination));

        Assert.Equal("Route.InvalidOrigin", exception.Code);
    }

    [Theory]
    [InlineData(1, 0)]
    [InlineData(1, -1)]
    public void Create_WithInvalidDestination_ShouldThrowException(
        int origin,
        int destination)
    {
        var exception = Assert.Throws<DomainException>(
            () => new Route(origin, destination));

        Assert.Equal("Route.InvalidDestination", exception.Code);
    }

    [Fact]
    public void Create_WithSameCities_ShouldThrowException()
    {
        var exception = Assert.Throws<DomainException>(
            () => new Route(5, 5));

        Assert.Equal("Route.SameCities", exception.Code);
    }
}
