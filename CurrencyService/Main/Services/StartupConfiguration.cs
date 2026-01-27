using Hangfire;
using Hangfire.PostgreSql;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.Text;

namespace Services;

public static class StartupConfiguration
{
    public static void ConfigureServices(this IServiceCollection services, IConfiguration config)
    {
        var connStr = config.GetConnectionString("DefaultConnection");

        services.AddHangfire(c => c.UsePostgreSqlStorage(cc => cc.UseNpgsqlConnection(connStr)));
        services.AddHangfireServer();
        services.AddScoped<CurrencyUpdateJob>();
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
    }
}
