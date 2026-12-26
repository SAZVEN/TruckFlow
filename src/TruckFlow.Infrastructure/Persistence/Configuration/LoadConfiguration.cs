using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TruckFlow.Domain.Loads;

namespace TruckFlow.Infrastructure.Persistence.Configurations;

public sealed class LoadConfiguration
    : IEntityTypeConfiguration<Load>
{
    public void Configure(
        EntityTypeBuilder<Load> builder)
    {
        builder.ToTable("Loads");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Title)
            .HasMaxLength(150)
            .IsRequired();

        builder.Property(x => x.Description)
            .HasMaxLength(2000);

        builder.Property(x => x.WeightInKg)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(x => x.SuggestedPrice)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(x => x.Status)
            .HasConversion<int>()
            .IsRequired();

        builder.Property(x => x.CreatedAt)
            .IsRequired();

        builder.Property(x => x.UpdatedAt);

        builder.Property(x => x.RowVersion)
    .IsRowVersion()
    .IsConcurrencyToken();
    }
}