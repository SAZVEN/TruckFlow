
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TruckFlow.Domain.Trips;

namespace TruckFlow.Infrastructure.Persistence.Configurations;

public sealed class TripConfiguration
    : IEntityTypeConfiguration<Trip>
{
    public void Configure(EntityTypeBuilder<Trip> builder)
    {
        builder.ToTable("Trips");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.LoadId)
            .IsRequired();

        builder.Property(x => x.OfferId)
            .IsRequired();

        builder.Property(x => x.DriverId)
            .IsRequired();

        builder.Property(x => x.VehicleId)
            .IsRequired();

        builder.OwnsOne(
            x => x.AgreedPrice,
            money =>
            {
                money.Property(x => x.Amount)
                    .HasColumnName("AgreedPrice")
                    .HasPrecision(18, 2)
                    .IsRequired();

                money.Property(x => x.Currency)
                    .HasColumnName("Currency")
                    .HasMaxLength(3)
                    .IsRequired();
            });

        builder.Navigation(x => x.AgreedPrice)
            .IsRequired();

        builder.Property(x => x.CommissionPercentage)
            .HasPrecision(5, 2)
            .IsRequired();

        builder.Property(x => x.Status)
            .HasConversion<int>()
            .IsRequired();

        builder.Property(x => x.CreatedAt)
            .IsRequired();

        builder.HasIndex(x => x.OfferId)
            .IsUnique();
    }
}
