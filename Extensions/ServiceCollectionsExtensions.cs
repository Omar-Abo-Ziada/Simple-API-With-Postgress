using Microsoft.EntityFrameworkCore;

using WebApplication1.Data;

namespace WebApplication1.Extensions;

public static class ServiceCollectionsExtensions
{
    public static IServiceCollection RegisterContext(this IServiceCollection services, WebApplicationBuilder builder)
    {
        string? defaultConnection = builder.Configuration.GetConnectionString("DefaultConnection");

        if (string.IsNullOrEmpty(defaultConnection))
            throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

        _ = services.AddDbContext<ApplicationDbContext>(options =>
            options.UseNpgsql(defaultConnection));

        return services;
    }
}
