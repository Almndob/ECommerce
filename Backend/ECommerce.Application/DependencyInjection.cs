using ECommerce.Application.Features.Carts;
using ECommerce.Application.Features.Categories;
using ECommerce.Application.Features.Products;
using Microsoft.Extensions.DependencyInjection;

namespace ECommerce.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(
        this IServiceCollection services)
    {
        services.AddScoped<CategoryService>();
        services.AddScoped<ProductService>();
        services.AddScoped<CartService>();
        return services;
    }
}