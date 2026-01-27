using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure;

public static class StartupConfiguration
{
    public static void ConfigureInfrastructure(this IServiceCollection services, IConfiguration config)
    {
        var connStr = config.GetConnectionString("DefaultConnection");

        services.AddEntityFrameworkNpgsql()
            .AddDbContext<Repository>(options =>
            {
                options.UseNpgsql(connStr);
            });
    }
}
