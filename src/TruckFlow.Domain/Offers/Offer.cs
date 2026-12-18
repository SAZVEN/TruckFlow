using TruckFlow.Domain.Common;
using TruckFlow.Domain.Exceptions;

namespace TruckFlow.Domain.Offers;

public sealed class Offer : Entity<Guid>
{
    public Guid LoadId { get; private set; }

    public Guid DriverId { get; private set; }

    public Guid VehicleId { get; private set; }

    public Money ProposedPrice { get; private set; }

    public OfferStatus Status { get; private set; }

    public DateTimeOffset CreatedAt { get; private set; }

    private Offer()
    {
    }

    public Offer(
        Guid loadId,
        Guid driverId,
        Guid vehicleId,
        Money proposedPrice,
        DateTimeOffset now)
    {
        if (loadId == Guid.Empty)
            throw new DomainException(
                "Offer.InvalidLoad",
                "Load identifier is required.");

        if (driverId == Guid.Empty)
            throw new DomainException(
                "Offer.InvalidDriver",
                "Driver identifier is required.");

        if (vehicleId == Guid.Empty)
            throw new DomainException(
                "Offer.InvalidVehicle",
                "Vehicle identifier is required.");

        ArgumentNullException.ThrowIfNull(proposedPrice);

        if (proposedPrice.Amount <= 0)
            throw new DomainException(
                "Offer.InvalidPrice",
                "Offer price must be greater than zero.");

        Id = Guid.CreateVersion7();

        LoadId = loadId;

        DriverId = driverId;

        VehicleId = vehicleId;

        ProposedPrice = proposedPrice;

        Status = OfferStatus.Pending;

        CreatedAt = now.ToUniversalTime();
    }

    public void Withdraw()
    {
        if (Status != OfferStatus.Pending)
            throw new DomainException(
                "Offer.InvalidWithdrawStatus",
                "Only pending offers can be withdrawn.");

        Status = OfferStatus.Withdrawn;
    }

    public void Accept()
    {
        if (Status != OfferStatus.Pending)
            throw new DomainException(
                "Offer.InvalidAcceptStatus",
                "Only pending offers can be accepted.");

        Status = OfferStatus.Accepted;
    }

    public void Reject()
    {
        if (Status != OfferStatus.Pending)
            throw new DomainException(
                "Offer.InvalidRejectStatus",
                "Only pending offers can be rejected.");

        Status = OfferStatus.Rejected;
    }
}