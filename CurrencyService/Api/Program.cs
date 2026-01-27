using Hangfire;
using Infrastructure;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Services;
using System.Threading;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

builder.Services.ConfigureInfrastructure(builder.Configuration);
builder.Services.ConfigureServices(builder.Configuration);

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    // Force the creation of JobStorage
    _ = scope.ServiceProvider.GetRequiredService<JobStorage>();
    RecurringJob.AddOrUpdate<CurrencyUpdateJob>("getCurrencyRates", job => job.UpdateCurrenciesAsync(CancellationToken.None), Cron.Minutely());
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
