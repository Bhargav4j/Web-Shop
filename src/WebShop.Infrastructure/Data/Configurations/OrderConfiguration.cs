using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WebShop.Domain.Entities;

namespace WebShop.Infrastructure.Data.Configurations;

/// <summary>
/// Entity Framework configuration for Order entity
/// </summary>
public class OrderConfiguration : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        builder.ToTable("Orders");

        builder.HasKey(o => o.OrderID);

        builder.Property(o => o.FirstName)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(o => o.LastName)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(o => o.Country)
            .IsRequired()
            .HasMaxLength(30);

        builder.Property(o => o.Town)
            .IsRequired()
            .HasMaxLength(30);

        builder.Property(o => o.Email)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(o => o.Comment)
            .HasMaxLength(50);

        builder.Property(o => o.PhoneNumber)
            .HasMaxLength(20);

        builder.Property(o => o.CreatedBy)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(o => o.ModifiedBy)
            .HasMaxLength(100);

        builder.Property(o => o.IsActive)
            .HasDefaultValue(true);

        builder.HasOne(o => o.Delivery)
            .WithMany(d => d.Orders)
            .HasForeignKey(o => o.DeliveryID)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
