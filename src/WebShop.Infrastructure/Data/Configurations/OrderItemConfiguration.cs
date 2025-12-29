using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WebShop.Domain.Entities;

namespace WebShop.Infrastructure.Data.Configurations;

/// <summary>
/// Entity Framework configuration for OrderItem entity
/// </summary>
public class OrderItemConfiguration : IEntityTypeConfiguration<OrderItem>
{
    public void Configure(EntityTypeBuilder<OrderItem> builder)
    {
        builder.ToTable("OrderItems");

        builder.HasKey(oi => oi.OrderItemID);

        builder.Property(oi => oi.CreatedBy)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(oi => oi.ModifiedBy)
            .HasMaxLength(100);

        builder.Property(oi => oi.IsActive)
            .HasDefaultValue(true);

        builder.HasOne(oi => oi.Order)
            .WithMany(o => o.OrderedItems)
            .HasForeignKey(oi => oi.OrderID)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(oi => oi.Product)
            .WithMany(p => p.OrderItems)
            .HasForeignKey(oi => oi.ProductID)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
