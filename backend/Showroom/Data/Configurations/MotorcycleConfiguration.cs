using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

using Showroom.Models;

namespace Showroom.Data.Configurations;

public sealed class MotorcycleConfiguration : IEntityTypeConfiguration<Motorcycle>
{
    public void Configure(EntityTypeBuilder<Motorcycle> builder)
    {
        builder.ToTable("Motorcycles");

        builder.HasKey(motorcycle => motorcycle.Id);

        builder.Property(motorcycle => motorcycle.ModelName)
            .HasMaxLength(160);

        builder.Property(motorcycle => motorcycle.Version)
            .HasMaxLength(160);

        builder.Property(motorcycle => motorcycle.Price)
            .HasPrecision(12, 2);

        builder.Property(motorcycle => motorcycle.AvailabilityStatus)
            .HasConversion<string>()
            .HasMaxLength(32);

        builder.Property(motorcycle => motorcycle.Condition)
            .HasConversion<string>()
            .HasMaxLength(32);

        builder.Property(motorcycle => motorcycle.Description)
            .HasMaxLength(4000);

        builder.Property(motorcycle => motorcycle.TechnicalSpecifications)
            .HasMaxLength(4000);

        builder.HasOne(motorcycle => motorcycle.Brand)
            .WithMany(brand => brand.Motorcycles)
            .HasForeignKey(motorcycle => motorcycle.BrandId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(motorcycle => motorcycle.Category)
            .WithMany(category => category.Motorcycles)
            .HasForeignKey(motorcycle => motorcycle.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(motorcycle => motorcycle.BrandId);
        builder.HasIndex(motorcycle => motorcycle.CategoryId);
        builder.HasIndex(motorcycle => motorcycle.AvailabilityStatus);
        builder.HasIndex(motorcycle => motorcycle.Price);
    }
}
