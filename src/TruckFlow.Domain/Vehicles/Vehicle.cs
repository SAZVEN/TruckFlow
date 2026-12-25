using TruckFlow.Domain.Common;
using TruckFlow.Domain.Drivers;
using TruckFlow.Domain.Exceptions;

namespace TruckFlow.Domain.Vehicles;

public sealed class Vehicle : Entity<Guid>
{
    public DriverProfile Driver { get; private set; } = null!;
    public Guid DriverId { get; private set; }

    public int VehicleTypeId { get; private set; }

    public string PlateNumber { get; private set; } = null!;

    public decimal CapacityInKg { get; private set; }

    public VehicleStatus Status { get; private set; }

    private Vehicle()
    {
    }

    public Vehicle(
        Guid driverId,
        int vehicleTypeId,
        string plateNumber,
        decimal capacityInKg)
    {
        if (driverId == Guid.Empty)
            throw new DomainException(
                "Vehicle.InvalidDriver",
                "Driver identifier is required.");

        if (vehicleTypeId <= 0)
            throw new DomainException(
                "Vehicle.InvalidType",
                "Vehicle type is invalid.");

        if (string.IsNullOrWhiteSpace(plateNumber))
            throw new DomainException(
                "Vehicle.InvalidPlate",
                "Plate number is required.");

        if (capacityInKg <= 0)
            throw new DomainException(
                "Vehicle.InvalidCapacity",
                "Capacity must be greater than zero.");

        Id = Guid.CreateVersion7();

        DriverId = driverId;

        VehicleTypeId = vehicleTypeId;

        PlateNumber = plateNumber.Trim();

        CapacityInKg = capacityInKg;

        Status = VehicleStatus.PendingApproval;
    }

    public void Approve()
    {
        if (Status != VehicleStatus.PendingApproval)
            throw new DomainException(
                "Vehicle.InvalidApprovalStatus",
                "Only pending vehicles can be approved.");

        Status = VehicleStatus.Active;
    }

    public bool CanCarry(decimal loadWeight)
    {
        return Status == VehicleStatus.Active &&
               CapacityInKg >= loadWeight;
    }
}