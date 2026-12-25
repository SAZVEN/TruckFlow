using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TruckFlow.Domain.Drivers;
using TruckFlow.Domain.Vehicles;

namespace TruckFlow.Infrastructure.Persistence.Configurations;

public sealed class VehicleConfiguration
    : IEntityTypeConfiguration<Vehicle>
{
    public void Configure(
        EntityTypeBuilder<Vehicle> builder)
    {
        builder.ToTable("Vehicles");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.PlateNumber)
            .HasMaxLength(30)
            .IsRequired();

        builder.HasIndex(x => x.PlateNumber)
            .IsUnique();

        builder.Property(x => x.CapacityInKg)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(x => x.Status)
            .HasConversion<int>()
            .IsRequired();

        builder.HasIndex(x => x.DriverId);

        builder.HasOne(x => x.Driver)
    .WithMany(x => x.Vehicles)
    .HasForeignKey(x => x.DriverId)
    .OnDelete(DeleteBehavior.Restrict);
    }
}