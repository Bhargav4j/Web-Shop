using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using WebShop.Domain.Entities;

namespace WebShop.Infrastructure.Data;

/// <summary>
/// Database initializer for seeding initial data
/// </summary>
public static class DbInitializer
{
    public static async Task InitializeAsync(WebShopDbContext context, ILogger logger)
    {
        try
        {
            // Ensure database is created
            await context.Database.EnsureCreatedAsync();

            // Check if data already exists
            if (await context.Products.AnyAsync())
            {
                logger.LogInformation("Database already seeded");
                return;
            }

            // Seed Roles
            var roles = new[]
            {
                new Role { RoleId = 1, Name = "admin", CreatedDate = DateTime.UtcNow, IsActive = true, CreatedBy = "System" },
                new Role { RoleId = 2, Name = "user", CreatedDate = DateTime.UtcNow, IsActive = true, CreatedBy = "System" }
            };
            context.Roles.AddRange(roles);
            await context.SaveChangesAsync();

            // Seed Users (Note: Passwords should be hashed in production)
            var users = new[]
            {
                new User { UserId = 1, Name = "admin", PasswordHash = "123123", RoleId = 1, CreatedDate = DateTime.UtcNow, IsActive = true, CreatedBy = "System" },
                new User { UserId = 2, Name = "tom@gmail.com", PasswordHash = "123456", RoleId = 2, CreatedDate = DateTime.UtcNow, IsActive = true, CreatedBy = "System" }
            };
            context.Users.AddRange(users);
            await context.SaveChangesAsync();

            // Seed Materials
            var materials = new[]
            {
                new Material { MaterialID = 1, MaterialName = "Cotton", CreatedDate = DateTime.UtcNow, IsActive = true, CreatedBy = "System" },
                new Material { MaterialID = 2, MaterialName = "Polypropylene", CreatedDate = DateTime.UtcNow, IsActive = true, CreatedBy = "System" },
                new Material { MaterialID = 3, MaterialName = "Nylon", CreatedDate = DateTime.UtcNow, IsActive = true, CreatedBy = "System" },
                new Material { MaterialID = 4, MaterialName = "Polyester", CreatedDate = DateTime.UtcNow, IsActive = true, CreatedBy = "System" }
            };
            context.Materials.AddRange(materials);
            await context.SaveChangesAsync();

            // Seed Delivery services
            var deliveries = new[]
            {
                new Delivery { DeliveryID = 1, DeliveryService = "InTime", DeliveryPrice = 30, CreatedDate = DateTime.UtcNow, IsActive = true, CreatedBy = "System" },
                new Delivery { DeliveryID = 2, DeliveryService = "Nova Poshta", DeliveryPrice = 35, CreatedDate = DateTime.UtcNow, IsActive = true, CreatedBy = "System" },
                new Delivery { DeliveryID = 3, DeliveryService = "Ukrposhta", DeliveryPrice = 40, CreatedDate = DateTime.UtcNow, IsActive = true, CreatedBy = "System" },
                new Delivery { DeliveryID = 4, DeliveryService = "Gunsel", DeliveryPrice = 45, CreatedDate = DateTime.UtcNow, IsActive = true, CreatedBy = "System" }
            };
            context.Deliveries.AddRange(deliveries);
            await context.SaveChangesAsync();

            // Seed Products
            var products = new List<Product>();
            for (int i = 1; i <= 42; i++)
            {
                int materialId = ((i - 1) / 10) + 1;
                if (materialId > 4) materialId = 1;

                products.Add(new Product
                {
                    Name = "Fishing Cord",
                    Description = $"Product {i}",
                    Diameter = 2 + (i % 5),
                    LargeImgPath = $"~/Images/cords/{i}.jpg",
                    ThumbImgPath = $"~/Images/cords/thumbs/{i}.jpg",
                    MaterialID = materialId,
                    PricePerMeter = 2 + (i % 60),
                    SKU = materialId == 1 ? "4862123" : materialId.ToString(),
                    CreatedDate = DateTime.UtcNow,
                    IsActive = true,
                    CreatedBy = "System"
                });
            }
            context.Products.AddRange(products);
            await context.SaveChangesAsync();

            logger.LogInformation("Database seeding completed successfully");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An error occurred while seeding the database");
            throw;
        }
    }
}
