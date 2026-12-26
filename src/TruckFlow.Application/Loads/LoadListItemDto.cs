namespace TruckFlow.Application.Loads;

public sealed record LoadListItemDto(
    Guid Id,
    string Title,
    int OriginCityId,
    int DestinationCityId,
    decimal WeightInKg,
    decimal SuggestedPrice,
    int RequiredVehicleTypeId,
    DateTimeOffset PickupDate,
    DateTimeOffset CreatedAt);