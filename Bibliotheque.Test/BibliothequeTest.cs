using System.Net;
using System.Numerics;
using System.Text.Json;
using Bibliotheque.Api.Controllers.Contracts;
using Bibliotheque.Domain;
using Bibliotheque.Test.Utilities;

namespace Bibliotheque.Test;

public class BibliothequeTest
{
    [Fact]
    public async Task LivrePresent()
    {
        // ETANT DONNE un livre présent en base
        var livre = new Livre(BigInteger.Zero);
        var api = new BibliothequeApiFixture().SimulerPrésenceLivre(livre);

        // QUAND on le demande par ID
        var response = await api.GetAsync($"Livre/{livre.ISBN13}", TestContext.Current.CancellationToken);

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
        var response = await api.GetAsync("Livre/0", TestContext.Current.CancellationToken);

        // ALORS une 404 est renvoyée
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}