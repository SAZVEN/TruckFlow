using TruckFlow.Domain.Exceptions;

namespace TruckFlow.Domain.Common;

public sealed record Route
{
    public int OriginCityId { get; }

    public int DestinationCityId { get; }

    public Route(
        int originCityId,
        int destinationCityId)
    {
        if (originCityId <= 0 ||
            destinationCityId <= 0)
        {
            throw new DomainException(
                "Route.InvalidCity",
                "City identifiers must be positive.");
        }

        if (originCityId == destinationCityId)
        {
            throw new DomainException(
                "Route.SameCities",
                "Origin and destination must be different.");
        }

        OriginCityId = originCityId;
        DestinationCityId = destinationCityId;       
    }
}