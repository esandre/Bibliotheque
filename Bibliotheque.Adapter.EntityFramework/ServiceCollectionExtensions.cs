using Bibliotheque.Api.Abstractions.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Bibliotheque.Adapter.EntityFramework;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddEntityFrameworkRepositories(this IServiceCollection services, Action<DbContextOptionsBuilder>? configuration = null)
    {
        configuration ??= _ => { };
        services.AddDbContext<BibliothequeDbContext>(configuration);

        return services.AddScoped<ILivreRepository, EntityFrameworkLivreRepository>();
    }
}