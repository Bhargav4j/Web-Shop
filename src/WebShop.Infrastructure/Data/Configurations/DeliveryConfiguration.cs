using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WebShop.Domain.Entities;

namespace WebShop.Infrastructure.Data.Configurations;

/// <summary>
/// EF Core entity configuration for Delivery
/// </summary>
public class DeliveryConfiguration : IEntityTypeConfiguration<Delivery>
{
    public void Configure(EntityTypeBuilder<Delivery> builder)
    {
        builder.ToTable("Delivery");

        builder.HasKey(d => d.DeliveryID);

        builder.Property(d => d.DeliveryService)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(d => d.DeliveryPrice)
            .IsRequired();

        builder.Property(d => d.CreatedBy)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(d => d.ModifiedBy)
            .HasMaxLength(100);

        builder.Property(d => d.CreatedDate)
            .IsRequired();

        builder.Property(d => d.IsActive)
            .IsRequired()
            .HasDefaultValue(true);

        builder.HasMany(d => d.Orders)
            .WithOne(o => o.Delivery)
            .HasForeignKey(o => o.DeliveryID)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
