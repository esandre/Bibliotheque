using Bibliotheque.Api.Client;
using Bibliotheque.Api.Ports.Repositories;
using Bibliotheque.Domain;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using System.Text.Json;
using Bibliotheque.Adapter.EntityFramework;

namespace Bibliotheque.Test.Utilities;

internal class BibliothequeApiFixture : IAsyncDisposable
{
    private const string DatabaseFolder = "C:/Temp/databases";
    private readonly WebApplicationFactory<Program> _factory;

    public BibliothequeApiFixture()
    {
        var databaseName = Guid.NewGuid().ToString();
        var databasePath = $"{DatabaseFolder}/{databaseName}.sql";

        _factory = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
        {
            builder.ConfigureAppConfiguration((context, _) =>
            {
                context.Configuration[ServiceCollectionExtensions.ConnectionStringKey] = $"DataSource={databasePath}";
            });

            builder.ConfigureTestServices(services =>
            {
                services.AddExceptionHandler<XUnitConsoleExceptionHandler>();
                services.AddProblemDetails();
            });
        });
    }

    public ApiClient Client => new (_factory.CreateDefaultClient(), JsonSerializerOptions);

    private JsonSerializerOptions JsonSerializerOptions => _factory.Services.GetRequiredService<JsonSerializerOptions>();

    public TService GetService<TService>(bool scoped = false) where TService : notnull
    {
        var serviceProvider = scoped ? _factory.Services.CreateScope().ServiceProvider : _factory.Services;
        return serviceProvider.GetRequiredService<TService>();
    }

    public async Task SimulerPrésenceLivresAsync(params Livre[] livres)
    {
        using var scope = _factory.Services.CreateScope();
        var repository = scope.ServiceProvider.GetRequiredService<ILivreRepository>();

        await Task.WhenAll(livres.Select(livre =>
            repository.AddOrReplaceAsync(livre, TestContext.Current.CancellationToken)));
    }

    private class XUnitConsoleExceptionHandler : IExceptionHandler
    {
        public ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {
            TestContext.Current.TestOutputHelper!.WriteLine(exception.ToString());

            return ValueTask.FromResult(false);
        }
    }

    public async ValueTask DisposeAsync()
    {
        await _factory.DisposeAsync();

        try
        {
            foreach (var file in Directory.EnumerateFiles(DatabaseFolder))
            {
                File.Delete(file);
            }
        }
        catch
        {
            // Not important
        }
    }
}