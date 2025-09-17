using System.Numerics;
using Bibliotheque.Domain;

namespace Bibliotheque.Api.Repositories;

public interface ILivreRepository
{
    public Task<Livre> FetchLivreAsync(BigInteger isbn13, CancellationToken token);
}