using Microsoft.Extensions.DependencyInjection;
using WebShop.Application.Mappings;
using WebShop.Application.Services;
using WebShop.Application.Interfaces;

namespace WebShop.Application.Extensions;

/// <summary>
/// Extension methods for registering Application services
/// </summary>
public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        // Register AutoMapper
        services.AddAutoMapper(cfg =>
        {
            cfg.AddProfile<MappingProfile>();
        });

        // Register Services
        services.AddScoped<IProductService, ProductService>();
        services.AddScoped<IOrderService, OrderService>();
        services.AddScoped<IMaterialService, MaterialService>();
        services.AddScoped<IDeliveryService, DeliveryService>();

        return services;
    }
}
