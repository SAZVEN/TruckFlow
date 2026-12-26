
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TruckFlow.Domain.Vehicles;

namespace TruckFlow.Infrastructure.Persistence.Configuration;

public sealed class VehicleTypeConfiguration
    : IEntityTypeConfiguration<VehicleType>
{
    public void Configure(
        EntityTypeBuilder<VehicleType> builder)
    {
        builder.ToTable("VehicleTypes");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Name)
            .HasMaxLength(100)
            .IsRequired();

        builder.HasData(
            new VehicleType(1, "Truck"),
            new VehicleType(2, "Trailer"),
            new VehicleType(3, "Pickup"));
    }
}
