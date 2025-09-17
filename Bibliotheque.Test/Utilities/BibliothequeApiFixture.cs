using System.Text.Json;
using Bibliotheque.Api.Repositories;
using Bibliotheque.Domain;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Moq;

namespace Bibliotheque.Test.Utilities;

internal class BibliothequeApiFixture
{
    private readonly WebApplicationFactory<Program> _factory;

    public BibliothequeApiFixture()
    {
        _factory = new WebApplicationFactory<Program>();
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
                serviceCollection.Replace(ServiceDescriptor.Singleton(Mock.Of<ILivreRepository>(m =>
                    m.FetchLivreAsync(livre.ISBN13, It.IsAny<CancellationToken>()) == Task.FromResult(livre)
                )));
            });
        }));
}