using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WebShop.Domain.Entities;

namespace WebShop.Infrastructure.Data.Configurations;

/// <summary>
/// EF Core entity configuration for Material
/// </summary>
public class MaterialConfiguration : IEntityTypeConfiguration<Material>
{
    public void Configure(EntityTypeBuilder<Material> builder)
    {
        builder.ToTable("Materials");

        builder.HasKey(m => m.MaterialID);

        builder.Property(m => m.MaterialName)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(m => m.CreatedBy)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(m => m.ModifiedBy)
            .HasMaxLength(100);

        builder.Property(m => m.CreatedDate)
            .IsRequired();

        builder.Property(m => m.IsActive)
            .IsRequired()
            .HasDefaultValue(true);

        builder.HasMany(m => m.Products)
            .WithOne(p => p.Material)
            .HasForeignKey(p => p.MaterialID)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
