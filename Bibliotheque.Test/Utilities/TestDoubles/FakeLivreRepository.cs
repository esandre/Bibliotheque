using System.Numerics;
using Bibliotheque.Api.Repositories;
using Bibliotheque.Domain;

namespace Bibliotheque.Test.Utilities.TestDoubles;

internal class FakeLivreRepository : ILivreRepository
{
    private readonly HashSet<Livre> _store;

    private FakeLivreRepository(IEnumerable<Livre> store)
    {
        _store = new HashSet<Livre>(store);
    }

    public static ILivreRepository Empty() => new FakeLivreRepository([]);

    public static ILivreRepository Containing(params Livre[] livres) => new FakeLivreRepository(livres);

    public ValueTask<Livre> FetchOneAsync(BigInteger isbn13, CancellationToken token) 
        => ValueTask.FromResult(_store.FirstOrDefault(livre => livre.ISBN13 == isbn13) 
                                ?? throw new KeyNotFoundException());

    public Task<bool> AddOrReplaceAsync(Livre livre, CancellationToken token) 
        => Task.FromResult(_store.Add(livre));

    public Task RemoveAsync(BigInteger isbn13, CancellationToken token)
    {
        _store.RemoveWhere(livre => livre.ISBN13 == isbn13);
        return Task.CompletedTask;
    }
}