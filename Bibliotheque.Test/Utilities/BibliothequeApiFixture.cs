using System.Text.Json;
using Bibliotheque.Domain;
using Bibliotheque.Test.Utilities.TestDoubles;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Bibliotheque.Test.Utilities;

internal class BibliothequeApiFixture
{
    private readonly WebApplicationFactory<Program> _factory;

    public BibliothequeApiFixture()
    {
        _factory = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
        {
            builder.ConfigureServices(serviceCollection =>
            {
                var descriptor = ServiceDescriptor.Singleton(FakeLivreRepository.Empty());

                serviceCollection.Replace(descriptor);
            });
        });
    }

    private BibliothequeApiFixture(WebApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

    public JsonSerializerOptions JsonSerializerOptions => _factory.Services.GetRequiredService<JsonSerializerOptions>();

    public Task<HttpResponseMessage> GetAsync(string uri, CancellationToken token) 
        => _factory.CreateDefaultClient().GetAsync(new Uri(uri, UriKind.Relative), token);

    public BibliothequeApiFixture SimulerPrésenceLivre(Livre livre) =>
        new(_factory.WithWebHostBuilder(builder =>
        {
            builder.ConfigureServices(serviceCollection =>
            {
                serviceCollection.Replace(ServiceDescriptor.Singleton(FakeLivreRepository.Containing(livre)));
            });
        }));
}