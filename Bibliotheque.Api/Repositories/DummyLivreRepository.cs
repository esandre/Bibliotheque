using System.Numerics;
using Bibliotheque.Domain;

namespace Bibliotheque.Api.Repositories;

public class DummyLivreRepository : ILivreRepository
{
    public ValueTask<Livre> FetchOneAsync(BigInteger isbn13, CancellationToken token)
    {
        throw new NotImplementedException();
    }

    public Task<bool> AddOrReplaceAsync(Livre livre, CancellationToken token)
    {
        throw new NotImplementedException();
    }

    public Task RemoveAsync(BigInteger isbn13, CancellationToken token)
    {
        throw new NotImplementedException();
    }
}