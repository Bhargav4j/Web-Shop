using Microsoft.Extensions.DependencyInjection;
using WebShop.Domain.Interfaces.Services;
using WebShop.Application.Services;

namespace WebShop.Application.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<IProductService, ProductService>();

        return services;
    }
}
