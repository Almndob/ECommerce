
using ECommerce.Application.Features.Auth.Interfaces;
using ECommerce.Infrastructure.Identity;
using ECommerce.Infrastructure.Persistence;
using ECommerce.Infrastructure.Services;

using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ECommerce.Infrastructure.Setting;
using ECommerce.Application.Features.Categories;
using ECommerce.Infrastructure.Repositories;
using ECommerce.Application.Features.Products;
using ECommerce.Application.Features.Carts;
namespace ECommerce.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // Map the JWT Class
        services.Configure<JWT>(
            configuration.GetSection("JWT"));

        // Register DbContext
        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(
                configuration.GetConnectionString("DefaultConnection")));

        // Register ASP.NET Core Identity
        services.AddIdentity<AppUser, IdentityRole>()
            .AddEntityFrameworkStores<AppDbContext>()
            .AddDefaultTokenProviders();

        // Register AuthService
        services.AddScoped<IAuthService, AuthService>();

        // Register TokenService
        services.AddScoped<TokenService>();

        //Register CategoryRepository
        services.AddScoped<ICategoryRepository, CategoryRepository>();
        //Register ProductRepository
        services.AddScoped<IProductRepository, ProductRepository>();
        // Register CartRepository
        services.AddScoped<ICartRepository, CartRepository>();
        return services;
    }
}
