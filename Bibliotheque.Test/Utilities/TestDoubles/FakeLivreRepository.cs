using System.Numerics;
using Bibliotheque.Api.Repositories;
using Bibliotheque.Domain;

namespace Bibliotheque.Test.Utilities.TestDoubles;

internal class FakeLivreRepository : ILivreRepository
{
    private readonly IEnumerable<Livre> _store;

    private FakeLivreRepository(IEnumerable<Livre> store)
    {
        _store = store;
    }

    public static ILivreRepository Empty() => new FakeLivreRepository([]);

    public static ILivreRepository Containing(params Livre[] livres) => new FakeLivreRepository(livres);

    public ValueTask<Livre> FetchLivreAsync(BigInteger isbn13, CancellationToken token) 
        => ValueTask.FromResult(_store.FirstOrDefault(livre => livre.ISBN13 == isbn13) 
                                ?? throw new KeyNotFoundException());
}