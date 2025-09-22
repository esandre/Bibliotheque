using Bibliotheque.Api.Ports.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Bibliotheque.Adapter.EntityFramework;

public static class ServiceCollectionExtensions
{
    public const string ConnectionStringKey = "ConnectionString";

    public static IServiceCollection AddEntityFrameworkRepositories(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<BibliothequeDbContext>(dbOptions => dbOptions.UseSqlite(configuration[ConnectionStringKey]));

        return services.AddScoped<ILivreRepository, EntityFrameworkLivreRepository>();
    }

    public static async Task EnsureDatabaseCreatedAsync(this IServiceProvider serviceProvider, CancellationToken token)
    {
        using var serviceScope = serviceProvider.GetRequiredService<IServiceScopeFactory>().CreateScope();
        var context = serviceScope.ServiceProvider.GetRequiredService<BibliothequeDbContext>();

        await context.Database.MigrateAsync(token);
        await context.Database.EnsureCreatedAsync(token);
    }
}