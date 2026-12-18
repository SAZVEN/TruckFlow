using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TruckFlow.Domain.Offers;

namespace TruckFlow.Infrastructure.Persistence.Configurations;

public sealed class OfferConfiguration
    : IEntityTypeConfiguration<Offer>
{
    public void Configure(
        EntityTypeBuilder<Offer> builder)
    {
        builder.ToTable("Offers");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.LoadId)
            .IsRequired();

        builder.Property(x => x.DriverId)
            .IsRequired();

        builder.Property(x => x.VehicleId)
            .IsRequired();

        builder.OwnsOne(
            x => x.ProposedPrice,
            money =>
            {
                money.Property(x => x.Amount)
                    .HasColumnName("ProposedPrice")
                    .HasPrecision(18, 2)
                    .IsRequired();

                money.Property(x => x.Currency)
                    .HasColumnName("Currency")
                    .HasMaxLength(3)
                    .IsRequired();
            });

        builder.Property(x => x.Status)
            .HasConversion<int>()
            .IsRequired();

        builder.Property(x => x.CreatedAt)
            .IsRequired();

        builder.HasIndex(x => new
        {
            x.LoadId,
            x.DriverId
        });
    }
}