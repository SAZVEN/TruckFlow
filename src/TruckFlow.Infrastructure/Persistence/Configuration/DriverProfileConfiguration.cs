using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TruckFlow.Domain.Drivers;

namespace TruckFlow.Infrastructure.Persistence.Configurations;

public sealed class DriverProfileConfiguration
    : IEntityTypeConfiguration<DriverProfile>
{
    public void Configure(
        EntityTypeBuilder<DriverProfile> builder)
    {
        builder.ToTable("DriverProfiles");

        builder.HasKey(x => x.Id);

        builder.HasIndex(x => x.UserId)
            .IsUnique();

        builder.Property(x => x.FirstName)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(x => x.LastName)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(x => x.NationalCode)
            .HasMaxLength(20)
            .IsRequired();

        builder.HasIndex(x => x.NationalCode)
            .IsUnique();

        builder.Property(x => x.Status)
            .HasConversion<int>()
            .IsRequired();

        builder.HasMany(x => x.Vehicles)
    .WithOne(x => x.Driver)
    .HasForeignKey(x => x.DriverId)
    .OnDelete(DeleteBehavior.Restrict);

    }
}