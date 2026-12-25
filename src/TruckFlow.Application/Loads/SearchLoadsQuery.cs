namespace TruckFlow.Application.Loads;

public sealed record SearchLoadsQuery(
    int? OriginCityId = null,
    int? DestinationCityId = null,
    int? VehicleTypeId = null,
    decimal? MinWeight = null,
    decimal? MaxWeight = null,
    decimal? MinPrice = null,
    decimal? MaxPrice = null,
    string? Search = null,
    LoadSort Sort = LoadSort.Newest,
    int Page = 1,
    int PageSize = 20);