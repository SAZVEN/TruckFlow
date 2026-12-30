using FluentValidation.TestHelper;
using TruckFlow.Application.Loads;
using Xunit;

namespace TruckFlow.Application.Tests.Loads;

public sealed class SearchLoadsQueryValidatorTests
{
    private readonly SearchLoadsQueryValidator _validator =
        new();

    [Fact]
    public void Validate_WithValidQuery_ShouldSucceed()
    {
        var query = new SearchLoadsQuery(
            OriginCityId: 1,
            MinWeight: 1000,
            MaxWeight: 5000,
            Page: 1,
            PageSize: 20);

        var result = _validator.TestValidate(query);

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(-100)]
    public void Validate_WithInvalidPage_ShouldFail(
        int page)
    {
        var query = new SearchLoadsQuery(
            Page: page);

        var result = _validator.TestValidate(query);

        result.ShouldHaveValidationErrorFor(
            x => x.Page);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(101)]
    [InlineData(1000)]
    public void Validate_WithInvalidPageSize_ShouldFail(
        int pageSize)
    {
        var query = new SearchLoadsQuery(
            PageSize: pageSize);

        var result = _validator.TestValidate(query);

        result.ShouldHaveValidationErrorFor(
            x => x.PageSize);
    }

    [Fact]
    public void Validate_WithInvalidWeightRange_ShouldFail()
    {
        var query = new SearchLoadsQuery(
            MinWeight: 10000,
            MaxWeight: 5000);

        var result = _validator.TestValidate(query);

        result.ShouldHaveValidationErrorFor(
            x => x.MaxWeight);
    }

    [Fact]
    public void Validate_WithInvalidPriceRange_ShouldFail()
    {
        var query = new SearchLoadsQuery(
            MinPrice: 100000,
            MaxPrice: 50000);

        var result = _validator.TestValidate(query);

        result.ShouldHaveValidationErrorFor(
            x => x.MaxPrice);
    }

    [Fact]
    public void Validate_WithLongSearchText_ShouldFail()
    {
        var query = new SearchLoadsQuery(
            Search: new string('A', 101));

        var result = _validator.TestValidate(query);

        result.ShouldHaveValidationErrorFor(
            x => x.Search);
    }

    [Fact]
    public void Validate_WithInvalidSort_ShouldFail()
    {
        var query = new SearchLoadsQuery(
            Sort: (LoadSort)999);

        var result = _validator.TestValidate(query);

        result.ShouldHaveValidationErrorFor(
            x => x.Sort);
    }
}