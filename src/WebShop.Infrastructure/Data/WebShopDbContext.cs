using Microsoft.EntityFrameworkCore;
using WebShop.Domain.Entities;

namespace WebShop.Infrastructure.Data;

/// <summary>
/// Database context for WebShop application
/// </summary>
public class WebShopDbContext : DbContext
{
    public WebShopDbContext(DbContextOptions<WebShopDbContext> options) : base(options)
    {
    }

    public DbSet<Product> Products { get; set; } = null!;
    public DbSet<Material> Materials { get; set; } = null!;
    public DbSet<Order> Orders { get; set; } = null!;
    public DbSet<OrderItem> OrderItems { get; set; } = null!;
    public DbSet<Delivery> Delivery { get; set; } = null!;
    public DbSet<User> Users { get; set; } = null!;
    public DbSet<Role> Roles { get; set; } = null!;
    public DbSet<Message> Messages { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(typeof(WebShopDbContext).Assembly);

        SeedData(modelBuilder);
    }

    private static void SeedData(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Role>().HasData(
            new Role { RoleId = 1, Name = "admin", CreatedDate = DateTime.UtcNow, IsActive = true, CreatedBy = "System" },
            new Role { RoleId = 2, Name = "user", CreatedDate = DateTime.UtcNow, IsActive = true, CreatedBy = "System" }
        );

        modelBuilder.Entity<User>().HasData(
            new User { UserId = 1, Name = "admin", Password = "123123", RoleId = 1, CreatedDate = DateTime.UtcNow, IsActive = true, CreatedBy = "System" },
            new User { UserId = 2, Name = "tom@gmail.com", Password = "123456", RoleId = 2, CreatedDate = DateTime.UtcNow, IsActive = true, CreatedBy = "System" }
        );

        modelBuilder.Entity<Material>().HasData(
            new Material { MaterialID = 1, MaterialName = "Хлопок", CreatedDate = DateTime.UtcNow, IsActive = true, CreatedBy = "System" },
            new Material { MaterialID = 2, MaterialName = "Полипропилен", CreatedDate = DateTime.UtcNow, IsActive = true, CreatedBy = "System" },
            new Material { MaterialID = 3, MaterialName = "Капрон", CreatedDate = DateTime.UtcNow, IsActive = true, CreatedBy = "System" },
            new Material { MaterialID = 4, MaterialName = "Полиэфир", CreatedDate = DateTime.UtcNow, IsActive = true, CreatedBy = "System" }
        );

        modelBuilder.Entity<Delivery>().HasData(
            new Delivery { DeliveryID = 1, DeliveryService = "Интайм", DeliveryPrice = 30, CreatedDate = DateTime.UtcNow, IsActive = true, CreatedBy = "System" },
            new Delivery { DeliveryID = 2, DeliveryService = "Новая почта", DeliveryPrice = 35, CreatedDate = DateTime.UtcNow, IsActive = true, CreatedBy = "System" },
            new Delivery { DeliveryID = 3, DeliveryService = "Укрпочта", DeliveryPrice = 40, CreatedDate = DateTime.UtcNow, IsActive = true, CreatedBy = "System" },
            new Delivery { DeliveryID = 4, DeliveryService = "Гюнсел", DeliveryPrice = 45, CreatedDate = DateTime.UtcNow, IsActive = true, CreatedBy = "System" }
        );
    }
}
