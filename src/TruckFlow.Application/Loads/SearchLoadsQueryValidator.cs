using FluentValidation;

namespace TruckFlow.Application.Loads;

public sealed class SearchLoadsQueryValidator
    : AbstractValidator<SearchLoadsQuery>
{
    public SearchLoadsQueryValidator()
    {
        RuleFor(x => x.Page)
            .InclusiveBetween(1, 100000)
            .WithMessage(
                "Page must be between 1 and 100000.");

        RuleFor(x => x.PageSize)
            .InclusiveBetween(1, 100)
            .WithMessage(
                "Page size must be between 1 and 100.");

        RuleFor(x => x.OriginCityId)
            .GreaterThan(0)
            .When(x => x.OriginCityId.HasValue)
            .WithMessage(
                "Origin city identifier is invalid.");

        RuleFor(x => x.DestinationCityId)
            .GreaterThan(0)
            .When(x => x.DestinationCityId.HasValue)
            .WithMessage(
                "Destination city identifier is invalid.");

        RuleFor(x => x.VehicleTypeId)
            .GreaterThan(0)
            .When(x => x.VehicleTypeId.HasValue)
            .WithMessage(
                "Vehicle type identifier is invalid.");

        RuleFor(x => x.MinWeight)
            .GreaterThanOrEqualTo(0)
            .When(x => x.MinWeight.HasValue)
            .WithMessage(
                "Minimum weight cannot be negative.");

        RuleFor(x => x.MaxWeight)
            .GreaterThanOrEqualTo(0)
            .When(x => x.MaxWeight.HasValue)
            .WithMessage(
                "Maximum weight cannot be negative.");

        RuleFor(x => x.MinPrice)
            .GreaterThanOrEqualTo(0)
            .When(x => x.MinPrice.HasValue)
            .WithMessage(
                "Minimum price cannot be negative.");

        RuleFor(x => x.MaxPrice)
            .GreaterThanOrEqualTo(0)
            .When(x => x.MaxPrice.HasValue)
            .WithMessage(
                "Maximum price cannot be negative.");

        RuleFor(x => x.Search)
            .MaximumLength(100)
            .WithMessage(
                "Search text cannot exceed 100 characters.");

        RuleFor(x => x.Sort)
            .IsInEnum()
            .WithMessage("Invalid sorting option.");

        RuleFor(x => x.MaxWeight)
            .GreaterThanOrEqualTo(x => x.MinWeight)
            .When(x =>
                x.MinWeight.HasValue &&
                x.MaxWeight.HasValue)
            .WithMessage(
                "Maximum weight cannot be less than minimum weight.");

        RuleFor(x => x.MaxPrice)
            .GreaterThanOrEqualTo(x => x.MinPrice)
            .When(x =>
                x.MinPrice.HasValue &&
                x.MaxPrice.HasValue)
            .WithMessage(
                "Maximum price cannot be less than minimum price.");
    }
}