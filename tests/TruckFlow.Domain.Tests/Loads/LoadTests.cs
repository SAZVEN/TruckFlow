using TruckFlow.Domain.Exceptions;
using TruckFlow.Domain.Loads;
using Xunit;

namespace TruckFlow.Domain.Tests.Loads;

public sealed class LoadTests
{
    private static readonly DateTimeOffset Now =
        new(2026, 1, 1, 10, 0, 0, TimeSpan.Zero);

    private static Load CreateValidLoad(
        decimal weight = 10000m,
        int originCityId = 1,
        int destinationCityId = 2,
        decimal price = 100000000m,
        string title = "Cement")
    {
        return new Load(
            shipperId: Guid.NewGuid(),
            title: title,
            originCityId: originCityId,
            destinationCityId: destinationCityId,
            weightInKg: weight,
            requiredVehicleTypeId: 1,
            suggestedPrice: price,
            pickupDate: Now.AddDays(3),
            expiresAt: Now.AddDays(2),
            now: Now);
    }

    [Fact]
    public void Create_WithValidData_ShouldCreateDraftLoad()
    {
        // Act
        var load = CreateValidLoad();

        // Assert
        Assert.NotEqual(Guid.Empty, load.Id);

        Assert.Equal(LoadStatus.Draft, load.Status);

        Assert.Equal(10000m, load.WeightInKg);

        Assert.Equal(Now, load.CreatedAt);

        Assert.Null(load.UpdatedAt);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(-100)]
    public void Create_WithInvalidWeight_ShouldThrowException(
        int weight)
    {
        // Act
        var exception = Assert.Throws<DomainException>(
            () => CreateValidLoad(weight: weight));

        // Assert
        Assert.Equal(
            "Load.InvalidWeight",
            exception.Code);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("    ")]
    public void Create_WithEmptyTitle_ShouldThrowException(
        string title)
    {
        var exception = Assert.Throws<DomainException>(
            () => CreateValidLoad(title: title));

        Assert.Equal(
            "Load.EmptyTitle",
            exception.Code);
    }

    [Fact]
    public void Create_WithSameCities_ShouldThrowException()
    {
        var exception = Assert.Throws<DomainException>(
            () => CreateValidLoad(
                originCityId: 1,
                destinationCityId: 1));

        Assert.Equal(
            "Load.InvalidRoute",
            exception.Code);
    }

    [Fact]
    public void Create_WithInvalidPrice_ShouldThrowException()
    {
        var exception = Assert.Throws<DomainException>(
            () => CreateValidLoad(price: 0));

        Assert.Equal(
            "Load.InvalidPrice",
            exception.Code);
    }

    [Fact]
    public void Publish_WhenDraft_ShouldPublishLoad()
    {
        // Arrange
        var load = CreateValidLoad();

        var publishTime = Now.AddHours(1);

        // Act
        load.Publish(publishTime);

        // Assert
        Assert.Equal(LoadStatus.Published, load.Status);

        Assert.Equal(publishTime, load.UpdatedAt);
    }

    [Fact]
    public void Publish_WhenAlreadyPublished_ShouldThrowException()
    {
        var load = CreateValidLoad();

        load.Publish(Now);

        var exception = Assert.Throws<DomainException>(
            () => load.Publish(Now));

        Assert.Equal(
            "Load.InvalidPublishStatus",
            exception.Code);
    }

    [Fact]
    public void Publish_WhenExpired_ShouldThrowException()
    {
        var load = CreateValidLoad();

        var exception = Assert.Throws<DomainException>(
            () => load.Publish(Now.AddDays(2)));

        Assert.Equal(
            "Load.Expired",
            exception.Code);
    }

    [Fact]
    public void Cancel_WhenPublished_ShouldCancelLoad()
    {
        var load = CreateValidLoad();

        load.Publish(Now);

        load.Cancel(Now.AddHours(1));

        Assert.Equal(
            LoadStatus.Cancelled,
            load.Status);
    }

    [Fact]
    public void Publish_WhenCancelled_ShouldThrowException()
    {
        var load = CreateValidLoad();

        load.Cancel(Now);

        Assert.Throws<DomainException>(
            () => load.Publish(Now));
    }

    [Fact]
    public void Expire_WhenExpirationReached_ShouldExpireLoad()
    {
        var load = CreateValidLoad();

        load.Publish(Now);

        load.Expire(Now.AddDays(2));

        Assert.Equal(
            LoadStatus.Expired,
            load.Status);
    }

    [Fact]
    public void Expire_BeforeExpiration_ShouldThrowException()
    {
        var load = CreateValidLoad();

        load.Publish(Now);

        var exception = Assert.Throws<DomainException>(
            () => load.Expire(Now.AddHours(1)));

        Assert.Equal(
            "Load.NotExpired",
            exception.Code);

        Assert.Equal(
            LoadStatus.Published,
            load.Status);
    }

    [Fact]
    public void ChangeWeight_WhenDraft_ShouldUpdateWeight()
    {
        var load = CreateValidLoad();

        load.ChangeWeight(15000m, Now.AddHours(1));

        Assert.Equal(15000m, load.WeightInKg);
    }

    [Fact]
    public void ChangeWeight_WhenPublished_ShouldThrowException()
    {
        var load = CreateValidLoad();

        load.Publish(Now);

        var exception = Assert.Throws<DomainException>(
            () => load.ChangeWeight(5000m, Now));

        Assert.Equal(
            "Load.NotEditable",
            exception.Code);

        Assert.Equal(10000m, load.WeightInKg);
    }
}