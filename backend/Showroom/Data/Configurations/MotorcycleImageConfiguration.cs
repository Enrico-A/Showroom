using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

using Showroom.Models;

namespace Showroom.Data.Configurations;

public sealed class MotorcycleImageConfiguration : IEntityTypeConfiguration<MotorcycleImage>
{
    public void Configure(EntityTypeBuilder<MotorcycleImage> builder)
    {
        builder.ToTable("MotorcycleImages");

        builder.HasKey(image => image.Id);

        builder.Property(image => image.ImageUrl)
            .HasMaxLength(1024);

        builder.Property(image => image.AltText)
            .HasMaxLength(200);

        builder.HasOne(image => image.Motorcycle)
            .WithMany(motorcycle => motorcycle.Images)
            .HasForeignKey(image => image.MotorcycleId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(image => new { image.MotorcycleId, image.DisplayOrder });
    }
}
