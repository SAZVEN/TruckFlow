using System.ComponentModel.DataAnnotations;
using TruckFlow.Application.Loads;

namespace TruckFlow.Api.Contracts.Loads;

public sealed class SearchLoadsRequest
    : IValidatableObject
{
    [Range(1, int.MaxValue)]
    public int? OriginCityId { get; init; }

    [Range(1, int.MaxValue)]
    public int? DestinationCityId { get; init; }

    [Range(1, int.MaxValue)]
    public int? VehicleTypeId { get; init; }

    public decimal? MinWeight { get; init; }

    public decimal? MaxWeight { get; init; }

    public decimal? MinPrice { get; init; }

    public decimal? MaxPrice { get; init; }

    [MaxLength(100)]
    public string? Search { get; init; }

    [EnumDataType(typeof(LoadSort))]
    public LoadSort Sort { get; init; }
        = LoadSort.Newest;

    [Range(1, 100000)]
    public int Page { get; init; } = 1;

    [Range(1, 100)]
    public int PageSize { get; init; } = 20;

    public IEnumerable<ValidationResult> Validate(
        ValidationContext validationContext)
    {
        if (MinWeight < 0 || MaxWeight < 0)
        {
            yield return new ValidationResult(
                "Weight cannot be negative.",
                [nameof(MinWeight), nameof(MaxWeight)]);
        }

        if (MinPrice < 0 || MaxPrice < 0)
        {
            yield return new ValidationResult(
                "Price cannot be negative.",
                [nameof(MinPrice), nameof(MaxPrice)]);
        }

        if (MinWeight > MaxWeight)
        {
            yield return new ValidationResult(
                "Minimum weight cannot exceed maximum weight.",
                [nameof(MinWeight), nameof(MaxWeight)]);
        }

        if (MinPrice > MaxPrice)
        {
            yield return new ValidationResult(
                "Minimum price cannot exceed maximum price.",
                [nameof(MinPrice), nameof(MaxPrice)]);
        }
    }
}