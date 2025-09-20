using System.Net;
using System.Text.Json;
using Bibliotheque.Api.Abstractions.Repositories;
using Bibliotheque.Api.Controllers.Contracts;
using Bibliotheque.Domain;
using Bibliotheque.Test.Utilities;
using Bibliotheque.Test.Utilities.TestData;

namespace Bibliotheque.Test;

public class BibliothequeTest
{
    public static TheoryData<Livre> VariationsLivre() => [LivreFactory.Stub, LivreFactory.RandomValid, LivreFactory.Example];

    [Fact]
    public async Task ListeLivres()
    {
        // ETANT DONNE une base contenant 2 livres
        Livre[] livres = [LivreFactory.RandomValid, LivreFactory.RandomValid];
        var api = new BibliothequeApiFixture();
        await api.SimulerPrésenceLivresAsync(livres);

        // QUAND on en demande la liste
        var response = await api.GetAsync("Livres");
        response.EnsureSuccessStatusCode();

        // ALORS les livres renvoyés sont équivalents
        var content = await JsonSerializer.DeserializeAsync<LivreOutputContract[]>(
            await response.Content.ReadAsStreamAsync(TestContext.Current.CancellationToken),
            api.JsonSerializerOptions,
            cancellationToken: TestContext.Current.CancellationToken
        );

        var livresObtenus = content!.ToDictionary(livre => livre.ISBN13, livre => livre);

        foreach (var livreAttendu in livres)
        {
            var livreObtenu = livresObtenus[livreAttendu.ISBN13];

            Assert.Equal(livreAttendu.Auteur, livreObtenu.Auteur);
            Assert.Equal(livreAttendu.DatePublication, livreObtenu.DatePublication);
            Assert.Equal(livreAttendu.Genre, Genre.Parse(livreObtenu.Genre));
            Assert.Equal(livreAttendu.Résumé, livreObtenu.Resume);
            Assert.Equal(livreAttendu.Titre, livreObtenu.Titre);
        }
    }

    [Theory]
    [MemberData(nameof(VariationsLivre))]
    public async Task AjoutLivre(Livre livre)
    {
        // ETANT DONNE une base vide
        var api = new BibliothequeApiFixture();

        // QUAND on ajoute un livre
        var putResponse = await api.PutAsync($"Livres/{livre.ISBN13}",
            new LivreInputDataContract(
                livre.Titre,
                livre.Auteur,
                livre.DatePublication,
                livre.Résumé,
                livre.Genre.ToString()));

        // ALORS celui-ci est désormais connu
        Assert.Equal(HttpStatusCode.Created, putResponse.StatusCode);

        var livreRepository = api.GetService<ILivreRepository>(true);
        
        var found = await livreRepository.FetchOneAsync(livre.ISBN13, TestContext.Current.CancellationToken);
        Assert.Equal(livre, found, new LivreFullDataEqualityComparer());
    }

    [Theory]
    [MemberData(nameof(VariationsLivre))]
    public async Task EditionLivre(Livre modifications)
    {
        // ETANT DONNE un livre présent en base
        var livre = LivreFactory.Stub;
        var api = new BibliothequeApiFixture();
        await api.SimulerPrésenceLivresAsync(livre);

        // QUAND on édite ce livre
        var putResponse = await api.PutAsync(
            $"Livres/{livre.ISBN13}", 
            new LivreInputDataContract(
                modifications.Titre, 
                modifications.Auteur, 
                modifications.DatePublication, 
                modifications.Résumé, 
                modifications.Genre.ToString()));

        // ALORS celui-ci est modifié
        Assert.Equal(HttpStatusCode.Accepted, putResponse.StatusCode);

        var livreRepository = api.GetService<ILivreRepository>(true);
        
        var found = await livreRepository.FetchOneAsync(livre.ISBN13, TestContext.Current.CancellationToken);
        Assert.Equal(modifications, found, new LivreFullDataEqualityComparer(false));
    }

    [Fact]
    public async Task GetLivrePresent()
    {
        // ETANT DONNE un livre présent en base
        var livre = LivreFactory.Stub;
        var api = new BibliothequeApiFixture();
        await api.SimulerPrésenceLivresAsync(livre);

        // QUAND on le demande par ID
        var response = await api.GetAsync($"Livres/{livre.ISBN13}");

        // ALORS l'entité renvoyée est équivalente
        response.EnsureSuccessStatusCode();

        var content = await JsonSerializer.DeserializeAsync<LivreOutputContract>(
            await response.Content.ReadAsStreamAsync(TestContext.Current.CancellationToken),
            api.JsonSerializerOptions,
            cancellationToken: TestContext.Current.CancellationToken
        );

        Assert.Equal(livre.ISBN13, content!.ISBN13);
        Assert.Equal(livre.Auteur, content.Auteur);
        Assert.Equal(livre.DatePublication, content.DatePublication);
        Assert.Equal(livre.Genre, Genre.Parse(content.Genre));
        Assert.Equal(livre.Résumé, content.Resume);
        Assert.Equal(livre.Titre, content.Titre);
    }

    [Fact]
    public async Task GetLivreAbsent()
    {
        // ETANT DONNE
        var api = new BibliothequeApiFixture();

        // QUAND on demande un livre inconnu
        var response = await api.GetAsync("Livres/0");

        // ALORS une 404 est renvoyée
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task DeleteLivrePresent()
    {
        // ETANT DONNE un livre présent en base
        var livre = LivreFactory.Stub;
        var api = new BibliothequeApiFixture();
        await api.SimulerPrésenceLivresAsync(livre);

        // QUAND on le supprime
        var response = await api.DeleteAsync($"Livres/{livre.ISBN13}");

        // ALORS une 204 est renvoyée
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

        // ET le repository ne le contient plus 
        var livreRepository = api.GetService<ILivreRepository>(true);

        await Assert.ThrowsAsync<KeyNotFoundException>(async () =>
            await livreRepository.FetchOneAsync(livre.ISBN13, TestContext.Current.CancellationToken)
        );
    }

    [Fact]
    public async Task DeleteLivreAbsent()
    {
        // ETANT DONNE
        var api = new BibliothequeApiFixture();

        // QUAND on demande un livre inconnu
        var response = await api.DeleteAsync("Livres/0");

        // ALORS une 204 est renvoyée
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
    }
}