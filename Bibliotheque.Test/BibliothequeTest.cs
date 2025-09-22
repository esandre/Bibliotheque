using Bibliotheque.Api.Ports.Repositories;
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
        await using var api = new BibliothequeApiFixture();
        await api.SimulerPrésenceLivresAsync(livres);

        // QUAND on en demande la liste
        var response = await api.Client.GetLivresAsync(TestContext.Current.CancellationToken);
        var livresObtenus = response.ToDictionary(livre => livre.ISBN13, livre => livre);

        foreach (var livreAttendu in livres)
        {
            var livreObtenu = livresObtenus[livreAttendu.ISBN13];
            Assert.Equal(livreAttendu, livreObtenu, new LivreFullDataEqualityComparer());
        }
    }

    [Theory]
    [MemberData(nameof(VariationsLivre))]
    public async Task AjoutLivre(Livre livre)
    {
        // ETANT DONNE une base vide
        await using var api = new BibliothequeApiFixture();

        // QUAND on ajoute un livre
        var entryCreated = await api.Client.PutLivreAsync(
            livre, 
            TestContext.Current.CancellationToken);

        // ALORS celui-ci est désormais connu
        Assert.True(entryCreated);

        var livreRepository = api.GetService<ILivreRepository>(true);
        
        var found = await livreRepository.FetchOneAsync(livre.ISBN13, TestContext.Current.CancellationToken);
        Assert.Equal(livre, found, new LivreFullDataEqualityComparer());
    }

    [Theory]
    [MemberData(nameof(VariationsLivre))]
    public async Task EditionLivre(Livre modifications)
    {
        // ETANT DONNE un livre présent en base
        var livre = LivreFactory.RandomValid;
        await using var api = new BibliothequeApiFixture();
        await api.SimulerPrésenceLivresAsync(livre);

        // QUAND on édite ce livre
        var livreModifié = new Livre(
            livre.ISBN13, 
            modifications.Titre, 
            modifications.Auteur,
            modifications.DatePublication, 
            modifications.Résumé, 
            modifications.Genre);

        var entryCreated = await api.Client.PutLivreAsync(
            livreModifié, 
            TestContext.Current.CancellationToken);

        // ALORS celui-ci est modifié
        Assert.False(entryCreated);

        var livreRepository = api.GetService<ILivreRepository>(true);
        
        var found = await livreRepository.FetchOneAsync(livre.ISBN13, TestContext.Current.CancellationToken);
        Assert.Equal(modifications, found, new LivreFullDataEqualityComparer(false));
    }

    [Fact]
    public async Task GetLivrePresent()
    {
        // ETANT DONNE un livre présent en base
        var livre = LivreFactory.Stub;
        await using var api = new BibliothequeApiFixture();
        await api.SimulerPrésenceLivresAsync(livre);

        // QUAND on le demande par ID
        var response = await api.Client.GetLivreAsync(isbn13: livre.ISBN13, TestContext.Current.CancellationToken);

        Assert.Equal(livre, response!, new LivreFullDataEqualityComparer());
    }

    [Fact]
    public async Task GetLivreAbsent()
    {
        // ETANT DONNE
        await using var api = new BibliothequeApiFixture();

        // QUAND on demande un livre inconnu
        var response = await api.Client.GetLivreAsync(isbn13: 0, TestContext.Current.CancellationToken);

        // ALORS une 404 est renvoyée
        Assert.Null(response);
    }

    [Fact]
    public async Task DeleteLivrePresent()
    {
        // ETANT DONNE un livre présent en base
        var livre = LivreFactory.Stub;
        await using var api = new BibliothequeApiFixture();
        await api.SimulerPrésenceLivresAsync(livre);

        // QUAND on le supprime
        await api.Client.DeleteLivreAsync(livre.ISBN13, TestContext.Current.CancellationToken);

        // ALORS le repository ne le contient plus 
        var livreRepository = api.GetService<ILivreRepository>(true);

        await Assert.ThrowsAsync<KeyNotFoundException>(async () =>
            await livreRepository.FetchOneAsync(livre.ISBN13, TestContext.Current.CancellationToken)
        );
    }

    [Fact]
    public async Task DeleteLivreAbsent()
    {
        // ETANT DONNE
        await using var api = new BibliothequeApiFixture();

        // QUAND on demande un livre inconnu
        await api.Client.DeleteLivreAsync(0, TestContext.Current.CancellationToken);
    }
}