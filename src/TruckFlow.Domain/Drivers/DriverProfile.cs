using TruckFlow.Domain.Common;
using TruckFlow.Domain.Exceptions;

namespace TruckFlow.Domain.Drivers;

public sealed class DriverProfile : Entity<Guid>
{
    private readonly List<Guid> _vehicleIds = [];

    public Guid UserId { get; private set; }

    public string FirstName { get; private set; } = null!;

    public string LastName { get; private set; } = null!;

    public string NationalCode { get; private set; } = null!;

    public DriverStatus Status { get; private set; }

    public IReadOnlyCollection<Guid> VehicleIds =>
        _vehicleIds.AsReadOnly();

    private DriverProfile()
    {
    }

    public DriverProfile(
        Guid userId,
        string firstName,
        string lastName,
        string nationalCode)
    {
        if (userId == Guid.Empty)
            throw new DomainException(
                "Driver.InvalidUser",
                "User identifier is required.");

        if (string.IsNullOrWhiteSpace(firstName))
            throw new DomainException(
                "Driver.InvalidFirstName",
                "First name is required.");

        if (string.IsNullOrWhiteSpace(lastName))
            throw new DomainException(
                "Driver.InvalidLastName",
                "Last name is required.");

        if (string.IsNullOrWhiteSpace(nationalCode))
            throw new DomainException(
                "Driver.InvalidNationalCode",
                "National code is required.");

        Id = Guid.CreateVersion7();

        UserId = userId;

        FirstName = firstName.Trim();

        LastName = lastName.Trim();

        NationalCode = nationalCode.Trim();

        Status = DriverStatus.PendingApproval;
    }

    public void Approve()
    {
        if (Status != DriverStatus.PendingApproval)
            throw new DomainException(
                "Driver.InvalidApprovalStatus",
                "Only pending drivers can be approved.");

        Status = DriverStatus.Active;
    }

    public void Suspend()
    {
        if (Status != DriverStatus.Active)
            throw new DomainException(
                "Driver.InvalidSuspendStatus",
                "Only active drivers can be suspended.");

        Status = DriverStatus.Suspended;
    }

    public void AddVehicle(Guid vehicleId)
    {
        if (vehicleId == Guid.Empty)
            throw new DomainException(
                "Driver.InvalidVehicle",
                "Vehicle identifier is required.");

        if (_vehicleIds.Contains(vehicleId))
            throw new DomainException(
                "Driver.DuplicateVehicle",
                "Vehicle is already assigned.");

        _vehicleIds.Add(vehicleId);
    }
}