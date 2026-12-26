
using TruckFlow.Domain.Drivers;
using Xunit;

namespace TruckFlow.Domain.Tests.Drivers;

public sealed class DriverProfileTests
{
    [Fact]
    public void Create_WithValidData_ShouldBePendingApproval()
    {
        // Arrange
        var userId = Guid.NewGuid();

        // Act
        var driver = new DriverProfile(
            userId,
            "Ali",
            "Ahmadi",
            "1234567890");

        // Assert
        Assert.Equal(
            DriverStatus.PendingApproval,
            driver.Status);
    }
}
