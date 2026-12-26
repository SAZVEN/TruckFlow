using TruckFlow.Domain.Common;
using TruckFlow.Domain.Exceptions;

namespace TruckFlow.Domain.Trips;

public sealed class Trip : Entity<Guid>
{
    public Guid LoadId { get; private set; }

    public Guid OfferId { get; private set; }

    public Guid DriverId { get; private set; }

    public Guid VehicleId { get; private set; }

    public Money AgreedPrice { get; private set; }

    public decimal CommissionPercentage { get; private set; }

    public TripStatus Status { get; private set; }

    public DateTimeOffset CreatedAt { get; private set; }

    private Trip()
    {
    }

    public Trip(
        Guid loadId,
        Guid offerId,
        Guid driverId,
        Guid vehicleId,
        Money agreedPrice,
        decimal commissionPercentage,
        DateTimeOffset now)
    {
        if (loadId == Guid.Empty ||
            offerId == Guid.Empty ||
            driverId == Guid.Empty ||
            vehicleId == Guid.Empty)
        {
            throw new DomainException(
                "Trip.InvalidReference",
                "Trip references are required.");
        }

        ArgumentNullException.ThrowIfNull(agreedPrice);

        if (agreedPrice.Amount <= 0)
            throw new DomainException(
                "Trip.InvalidPrice",
                "Agreed price must be greater than zero.");

        if (commissionPercentage is < 0 or > 100)
            throw new DomainException(
                "Trip.InvalidCommission",
                "Commission must be between zero and one hundred.");

        Id = Guid.CreateVersion7();

        LoadId = loadId;

        OfferId = offerId;

        DriverId = driverId;

        VehicleId = vehicleId;

        AgreedPrice = agreedPrice;

        CommissionPercentage = commissionPercentage;

        Status = TripStatus.Assigned;

        CreatedAt = now.ToUniversalTime();
    }

    public void ArriveAtPickup()
    {
        EnsureStatus(TripStatus.Assigned);

        Status = TripStatus.ArrivedAtPickup;
    }

    public void LoadCargo()
    {
        EnsureStatus(TripStatus.ArrivedAtPickup);

        Status = TripStatus.Loaded;
    }

    public void Start()
    {
        EnsureStatus(TripStatus.Loaded);

        Status = TripStatus.InTransit;
    }

    public void Deliver()
    {
        EnsureStatus(TripStatus.InTransit);

        Status = TripStatus.Delivered;
    }

    public void Complete()
    {
        EnsureStatus(TripStatus.Delivered);

        Status = TripStatus.Completed;
    }

    public void Cancel()
    {
        if (Status is TripStatus.Delivered or
            TripStatus.Completed or
            TripStatus.Cancelled)
        {
            throw new DomainException(
                "Trip.InvalidCancelStatus",
                "This trip cannot be cancelled.");
        }

        Status = TripStatus.Cancelled;
    }

    private void EnsureStatus(TripStatus expected)
    {
        if (Status != expected)
        {
            throw new DomainException(
                "Trip.InvalidTransition",
                $"Trip must be in {expected} status.");
        }
    }
}