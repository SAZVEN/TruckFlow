using Microsoft.Extensions.Time.Testing;
using Moq;
using TruckFlow.Application.Common.Models;
using TruckFlow.Application.Loads;
using Xunit;

namespace TruckFlow.Application.Tests.Loads;

public sealed class SearchLoadsServiceTests
{
    [Fact]
    public async Task SearchAsync_WithValidQuery_ShouldReturnResults()
    {
        // Arrange

        var storeMock = new Mock<ILoadReadStore>();

        var now = new DateTimeOffset(
            2026, 1, 1,
            10, 0, 0,
            TimeSpan.Zero);

        var timeProvider = new FakeTimeProvider(now);

        var query = new SearchLoadsQuery(
            OriginCityId: 1);

        var expectedResult = new PagedResult<LoadListItemDto>(
            Items: [],
            Page: 1,
            PageSize: 20,
            TotalCount: 0);

        storeMock
            .Setup(x => x.SearchPublishedAsync(
                query,
                now,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(expectedResult);

        var service = new SearchLoadsService(
            storeMock.Object,
            timeProvider);

        // Act

        var result = await service.SearchAsync(query);

        // Assert

        Assert.Equal(expectedResult, result);

        storeMock.Verify(
            x => x.SearchPublishedAsync(
                query,
                now,
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task SearchAsync_WithInvalidPage_ShouldFail(
        int page)
    {
        var storeMock = new Mock<ILoadReadStore>();

        var service = new SearchLoadsService(
            storeMock.Object,
            TimeProvider.System);

        var query = new SearchLoadsQuery(
            Page: page);

        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(
            () => service.SearchAsync(query));

        storeMock.VerifyNoOtherCalls();
    }
}