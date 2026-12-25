namespace TruckFlow.Domain.Vehicles;

public sealed class VehicleType
{
    public int Id { get; private set; }

    public string Name { get; private set; } = null!;

    private VehicleType()
    {
    }

    public VehicleType(int id, string name)
    {
        Id = id;
        Name = name;
    }
}