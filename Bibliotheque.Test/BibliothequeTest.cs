using System.Net;
using System.Text.Json;
using Bibliotheque.Api.Controllers.Contracts;
using Bibliotheque.Api.Repositories;
using Bibliotheque.Test.Utilities;
using Bibliotheque.Test.Utilities.Builder;

namespace Bibliotheque.Test;

public class BibliothequeTest
{
    [Fact]
    public async Task AjoutLivre()
    {
        // ETANT DONNE une base vide
        var api = new BibliothequeApiFixture();

        // QUAND on ajoute un livre
        var livre = LivreFactory.Stub;
        var putResponse = await api.PutAsync($"Livre/{livre.ISBN13}");

        // ALORS celui-ci est désormais connu
        Assert.Equal(HttpStatusCode.Created, putResponse.StatusCode);

        var livreRepository = api.GetService<ILivreRepository>();
        
        var found = await livreRepository.FetchLivreAsync(livre.ISBN13, TestContext.Current.CancellationToken);
        Assert.Equal(livre, found, new LivreFullDataEqualityComparer());
    }

    [Fact]
    public async Task EditionLivre()
    {
        // ETANT DONNE un livre présent en base
        var livre = LivreFactory.Stub;
        var api = new BibliothequeApiFixture().SimulerPrésenceLivre(livre);

        // QUAND on édite ce livre
        var putResponse = await api.PutAsync($"Livre/{livre.ISBN13}");

        // ALORS celui-ci est modifié
        Assert.Equal(HttpStatusCode.Accepted, putResponse.StatusCode);

        var livreRepository = api.GetService<ILivreRepository>();
        
        var found = await livreRepository.FetchLivreAsync(livre.ISBN13, TestContext.Current.CancellationToken);
        Assert.Equal(livre, found, new LivreFullDataEqualityComparer());
    }

    [Fact]
    public async Task LivrePresent()
    {
        // ETANT DONNE un livre présent en base
        var livre = LivreFactory.Stub;
        var api = new BibliothequeApiFixture().SimulerPrésenceLivre(livre);

        // QUAND on le demande par ID
        var response = await api.GetAsync($"Livre/{livre.ISBN13}");

        // ALORS l'entité renvoyée est équivalente
        response.EnsureSuccessStatusCode();

        var content = await JsonSerializer.DeserializeAsync<LivreOutputContract>(
            await response.Content.ReadAsStreamAsync(TestContext.Current.CancellationToken),
            api.JsonSerializerOptions,
            cancellationToken: TestContext.Current.CancellationToken
        );

        Assert.Equal(livre.ISBN13.ToString(), content!.ISBN13);
    }

    [Fact]
    public async Task LivreAbsent()
    {
        // ETANT DONNE
        var api = new BibliothequeApiFixture();

        // QUAND on demande un livre inconnu
        var response = await api.GetAsync("Livre/0");

        // ALORS une 404 est renvoyée
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}