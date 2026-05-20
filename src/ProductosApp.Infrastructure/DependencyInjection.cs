using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ProductosApp.Application.Interfaces;
using ProductosApp.Application.Services;
using ProductosApp.Domain.Interfaces;
using ProductosApp.Infrastructure.Persistence;
using ProductosApp.Infrastructure.Repositories;

namespace ProductosApp.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

        services.AddScoped<IProductoRepository, ProductoRepository>();
        services.AddScoped<IProductoService, ProductoService>();

        return services;
    }
}
