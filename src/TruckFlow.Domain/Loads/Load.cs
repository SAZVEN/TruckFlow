using TruckFlow.Domain.Common;
using TruckFlow.Domain.Exceptions;
using TruckFlow.Domain.Offers;

namespace TruckFlow.Domain.Loads;

public sealed class Load : Entity<Guid>
{
    private readonly List<Offer> _offers = [];
    public byte[] RowVersion { get; private set; } = [];
    public IReadOnlyCollection<Offer> Offers =>
        _offers.AsReadOnly();
    public const int MaxTitleLength = 150;

    public const int MaxDescriptionLength = 2000;

    public Guid ShipperId { get; private set; }

    public string Title { get; private set; } = null!;

    public string? Description { get; private set; }

    public int OriginCityId { get; private set; }

    public int DestinationCityId { get; private set; }

    public decimal WeightInKg { get; private set; }

    public int RequiredVehicleTypeId { get; private set; }

    public decimal SuggestedPrice { get; private set; }

    public DateTimeOffset PickupDate { get; private set; }

    public DateTimeOffset ExpiresAt { get; private set; }

    public LoadStatus Status { get; private set; }

    public DateTimeOffset CreatedAt { get; private set; }

    public DateTimeOffset? UpdatedAt { get; private set; }

    private Load()
    {
    }

    public Load(
        Guid shipperId,
        string title,
        int originCityId,
        int destinationCityId,
        decimal weightInKg,
        int requiredVehicleTypeId,
        decimal suggestedPrice,
        DateTimeOffset pickupDate,
        DateTimeOffset expiresAt,
        DateTimeOffset now,
        string? description = null)
    {
        ValidateShipper(shipperId);

        ValidateTitle(title);

        ValidateDescription(description);

        ValidateRoute(originCityId, destinationCityId);

        ValidateWeight(weightInKg);

        ValidateVehicleType(requiredVehicleTypeId);

        ValidatePrice(suggestedPrice);

        ValidateDates(pickupDate, expiresAt, now);

        Id = Guid.CreateVersion7();

        ShipperId = shipperId;

        Title = title.Trim();

        Description = description?.Trim();

        OriginCityId = originCityId;

        DestinationCityId = destinationCityId;

        WeightInKg = weightInKg;

        RequiredVehicleTypeId = requiredVehicleTypeId;

        SuggestedPrice = suggestedPrice;

        PickupDate = pickupDate.ToUniversalTime();

        ExpiresAt = expiresAt.ToUniversalTime();

        Status = LoadStatus.Draft;

        CreatedAt = now.ToUniversalTime();
    }

    public void Publish(DateTimeOffset now)
    {
        if (Status != LoadStatus.Draft)
        {
            throw new DomainException(
                "Load.InvalidPublishStatus",
                "Only draft loads can be published.");
        }

        if (ExpiresAt <= now)
        {
            throw new DomainException(
                "Load.Expired",
                "An expired load cannot be published.");
        }

        Status = LoadStatus.Published;

        UpdatedAt = now.ToUniversalTime();
    }

    public void Cancel(DateTimeOffset now)
    {
        if (Status is not (
            LoadStatus.Draft or LoadStatus.Published))
        {
            throw new DomainException(
                "Load.InvalidCancelStatus",
                "This load cannot be cancelled directly.");
        }

        Status = LoadStatus.Cancelled;

        UpdatedAt = now.ToUniversalTime();
    }

    public void Expire(DateTimeOffset now)
    {
        if (Status != LoadStatus.Published)
        {
            throw new DomainException(
                "Load.InvalidExpireStatus",
                "Only published loads can expire.");
        }

        if (ExpiresAt > now)
        {
            throw new DomainException(
                "Load.NotExpired",
                "The expiration time has not been reached.");
        }

        Status = LoadStatus.Expired;

        UpdatedAt = now.ToUniversalTime();
    }

    public void ChangeWeight(
        decimal newWeightInKg,
        DateTimeOffset now)
    {
        EnsureEditable();

        ValidateWeight(newWeightInKg);

        WeightInKg = newWeightInKg;

        UpdatedAt = now.ToUniversalTime();
    }

    public void ChangeSuggestedPrice(
        decimal newPrice,
        DateTimeOffset now)
    {
        EnsureEditable();

        ValidatePrice(newPrice);

        SuggestedPrice = newPrice;

        UpdatedAt = now.ToUniversalTime();
    }

    private void EnsureEditable()
    {
        if (Status != LoadStatus.Draft)
        {
            throw new DomainException(
                "Load.NotEditable",
                "Only draft loads can be edited.");
        }
    }

    private static void ValidateShipper(Guid shipperId)
    {
        if (shipperId == Guid.Empty)
        {
            throw new DomainException(
                "Load.InvalidShipper",
                "Shipper identifier is required.");
        }
    }

    private static void ValidateTitle(string title)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new DomainException(
                "Load.EmptyTitle",
                "Load title is required.");
        }

        if (title.Trim().Length > MaxTitleLength)
        {
            throw new DomainException(
                "Load.TitleTooLong",
                "Load title is too long.");
        }
    }

    private static void ValidateDescription(
        string? description)
    {
        if (description?.Length > MaxDescriptionLength)
        {
            throw new DomainException(
                "Load.DescriptionTooLong",
                "Load description is too long.");
        }
    }

    private static void ValidateRoute(
        int originCityId,
        int destinationCityId)
    {
        if (originCityId <= 0 || destinationCityId <= 0)
        {
            throw new DomainException(
                "Load.InvalidCity",
                "City identifiers must be positive.");
        }

        if (originCityId == destinationCityId)
        {
            throw new DomainException(
                "Load.InvalidRoute",
                "Origin and destination must be different.");
        }
    }

    private static void ValidateWeight(decimal weight)
    {
        if (weight <= 0)
        {
            throw new DomainException(
                "Load.InvalidWeight",
                "Weight must be greater than zero.");
        }
    }

    private static void ValidateVehicleType(int vehicleTypeId)
    {
        if (vehicleTypeId <= 0)
        {
            throw new DomainException(
                "Load.InvalidVehicleType",
                "Vehicle type is invalid.");
        }
    }

    private static void ValidatePrice(decimal price)
    {
        if (price <= 0)
        {
            throw new DomainException(
                "Load.InvalidPrice",
                "Suggested price must be greater than zero.");
        }
    }

    private static void ValidateDates(
        DateTimeOffset pickupDate,
        DateTimeOffset expiresAt,
        DateTimeOffset now)
    {
        if (pickupDate <= now)
        {
            throw new DomainException(
                "Load.InvalidPickupDate",
                "Pickup date must be in the future.");
        }

        if (expiresAt <= now || expiresAt > pickupDate)
        {
            throw new DomainException(
                "Load.InvalidExpirationDate",
                "Expiration must be in the future and no later than pickup.");
        }
    }
    public void ChangeTitle(
    string newTitle,
    DateTimeOffset now)
    {
        EnsureEditable();
        ValidateTitle(newTitle);

        Title = newTitle.Trim();

        UpdatedAt = now.ToUniversalTime();
    }
    public void ChangeRoute(
    int originCityId,
    int destinationCityId,
    DateTimeOffset now)
    {
        EnsureEditable();

        ValidateRoute(originCityId, destinationCityId);

        OriginCityId = originCityId;

        DestinationCityId = destinationCityId;

        UpdatedAt = now.ToUniversalTime();
    }

    public void Reschedule(
    DateTimeOffset pickupDate,
    DateTimeOffset expiresAt,
    DateTimeOffset now)
    {
        EnsureEditable();

        ValidateDates(pickupDate, expiresAt, now);

        PickupDate = pickupDate.ToUniversalTime();

        ExpiresAt = expiresAt.ToUniversalTime();

        UpdatedAt = now.ToUniversalTime();
    }




}


