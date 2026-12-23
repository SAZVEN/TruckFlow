
namespace TruckFlow.Application.Loads;

public sealed record LoadListItemDto(
    Guid Id,
    string Title,
    decimal WeightInKg,
    decimal SuggestedPrice,
    int OriginCityId,
    int DestinationCityId,
    int Status);
