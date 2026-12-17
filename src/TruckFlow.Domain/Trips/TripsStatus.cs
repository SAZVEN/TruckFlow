namespace TruckFlow.Domain.Trips;

public enum TripStatus
{
    Assigned = 1,
    ArrivedAtPickup = 2,
    Loaded = 3,
    InTransit = 4,
    Delivered = 5,
    Completed = 6,
    Cancelled = 7
}