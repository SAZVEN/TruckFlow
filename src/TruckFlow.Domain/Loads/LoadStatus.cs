namespace TruckFlow.Domain.Loads;

public enum LoadStatus
{
    Draft = 1,

    Published = 2,

    Assigned = 3,

    InTransit = 4,

    Delivered = 5,

    Completed = 6,

    Cancelled = 7,

    Expired = 8
}